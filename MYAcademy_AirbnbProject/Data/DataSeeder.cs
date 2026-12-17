using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Data
{
    public class DataSeeder
    {
        private readonly IMongoDatabase _database;
        private readonly MongoDbSettings _settings;
        private readonly Random _random = new(2026);  
        private readonly DateTime _today = DateTime.UtcNow.Date;

        public DataSeeder(IOptions<MongoDbSettings> options)
        {
            _settings = options.Value;
            var client = new MongoClient(_settings.ConnectionString);
            _database = client.GetDatabase(_settings.DatabaseName);
        }

        public async Task SeedAsync()
        {
            var houseCollection = _database.GetCollection<House>(_settings.HouseCollectionName);

            if (await houseCollection.CountDocumentsAsync(FilterDefinition<House>.Empty) > 0)
                return;

            var categories = CreateCategories();
            var districts = CreateDistricts();
            var amenities = CreateAmenities();
            var houses = CreateHouses(categories, districts, amenities);
            foreach (var district in districts.Where(d => string.IsNullOrEmpty(d.ImageUrl)))
                district.ImageUrl = houses.FirstOrDefault(h => h.DistrictId == district.DistrictId)?.ImageUrl ?? "";
            var users = CreateAppUsers();
            var reservations = CreateReservations(houses, users);
            var reviews = CreateReviews(houses, users);
            var admin = CreateAdmin();

            await _database.GetCollection<Category>(_settings.CategoryCollectionName).InsertManyAsync(categories);
            await _database.GetCollection<District>(_settings.DistrictCollectionName).InsertManyAsync(districts);
            await _database.GetCollection<Amenity>(_settings.AmenityCollectionName).InsertManyAsync(amenities);
            await houseCollection.InsertManyAsync(houses);
            await _database.GetCollection<AppUser>(_settings.AppUserCollectionName).InsertManyAsync(users);
            await _database.GetCollection<Reservation>(_settings.ReservationCollectionName).InsertManyAsync(reservations);
            await _database.GetCollection<Review>(_settings.ReviewCollectionName).InsertManyAsync(reviews);
            await _database.GetCollection<Admin>(_settings.AdminCollectionName).InsertOneAsync(admin);
        }

        private static List<Category> CreateCategories() => new()
        {
            NewCategory("Tarihi Daire", "Yüksek tavanlı, klasik Milano binalarında karakterli daireler.", "historic", true),
            NewCategory("Tasarım Loft", "Endüstriyel dokulu, tasarım odaklı geniş loftlar.", "city", true),
            NewCategory("Penthouse", "Şehir manzaralı, teraslı üst kat daireleri.", "luxury", true),
            NewCategory("Stüdyo", "Kısa konaklamalar için pratik ve ekonomik stüdyolar.", "home", false),
            NewCategory("Aile Evi", "Kalabalık aileler için geniş ve donanımlı evler.", "family", false),
            NewCategory("Kanal Evi", "Navigli kanallarına bakan, sosyal hayatın içindeki evler.", "lake", true)
        };

        private static Category NewCategory(string name, string description, string icon, bool showcase) => new()
        {
            CategoryId = NewId(),
            CategoryName = name,
            Description = description,
            Icon = icon,
            IsShowcase = showcase
        };

        private static List<District> CreateDistricts() => new()
        {
            NewDistrict("Duomo", "Katedral, Galleria ve alışveriş caddeleriyle şehrin kalbi.", 45.4642, 9.1900, true),
            NewDistrict("Brera", "Sanat galerileri ve Arnavut kaldırımlı sokaklarıyla bohem mahalle.", 45.4719, 9.1871, true),
            NewDistrict("Navigli", "Kanal kenarı restoranları ve gece hayatıyla ünlü bölge.", 45.4520, 9.1760, true),
            NewDistrict("Porta Nuova", "Gökdelenleri ve Bosco Verticale ile modern Milano.", 45.4840, 9.1900, true),
            NewDistrict("Isola", "Yerel kafeleri ve sokak sanatıyla genç ve canlı mahalle.", 45.4880, 9.1890, false),
            NewDistrict("Tortona", "Tasarım haftasının merkezi; showroom ve stüdyolar.", 45.4530, 9.1640, false),
            NewDistrict("Porta Romana", "Fondazione Prada'ya yakın, sakin ve şık yerleşim bölgesi.", 45.4510, 9.2030, false),
            NewDistrict("Città Studi", "Üniversitelere yakın, uygun fiyatlı ve sakin bölge.", 45.4780, 9.2270, false)
        };

        private static District NewDistrict(string name, string description, double lat, double lng, bool showcase) => new()
        {
            DistrictId = NewId(),
            DistrictName = name,
            Description = description,
            ImageUrl = StayImages.ForDistrict(name) ?? "",
            Latitude = lat,
            Longitude = lng,
            IsShowcase = showcase
        };

        private static List<Amenity> CreateAmenities()
        {
            var items = new (string Name, string Icon)[]
            {
                ("Wi-Fi", "wifi"), ("Klima", "ac"), ("Tam Donanımlı Mutfak", "kitchen"),
                ("Çamaşır Makinesi", "washer"), ("Otopark", "parking"), ("Asansör", "elevator"),
                ("Balkon / Teras", "balcony"), ("Merkezi Isıtma", "heating"), ("Akıllı TV", "tv"),
                ("Çalışma Alanı", "workspace"), ("Evcil Hayvan Kabul", "pet"), ("Kahve Makinesi", "coffee")
            };
            return items.Select(x => new Amenity { AmenityId = NewId(), AmenityName = x.Name, Icon = x.Icon }).ToList();
        }

        private List<House> CreateHouses(List<Category> categories, List<District> districts, List<Amenity> amenities)
        {
            var data = new (string Title, int D, int C, decimal Price, int Guests, int Bedrooms, int Beds, int Baths, int Sqm, string Address, bool Featured, int[] A)[]
            {
                ("Duomo Manzaralı Tarihi Daire",        0, 0, 210, 4, 2, 2, 1,  85, "Via Torino 21",                   true,  new[] { 0, 1, 2, 5, 7, 8 }),
                ("Galleria Yakını Lüks Penthouse",      0, 2, 420, 6, 3, 3, 2, 140, "Corso Vittorio Emanuele II 15",   true,  new[] { 0, 1, 2, 3, 5, 6, 8, 11 }),
                ("Via Dante Şık Stüdyo",                0, 3, 125, 2, 1, 1, 1,  38, "Via Dante 8",                     false, new[] { 0, 1, 2, 8 }),
                ("Mazzini Klasik Aile Dairesi",         0, 4, 240, 5, 2, 3, 2, 110, "Via Mazzini 4",                   false, new[] { 0, 1, 2, 3, 5, 7, 8 }),
                ("Brera Sanat Sokağında Tarihi Daire",  1, 0, 195, 3, 1, 2, 1,  70, "Via Fiori Chiari 12",             true,  new[] { 0, 1, 2, 7, 9, 11 }),
                ("Solferino Tasarım Loftu",             1, 1, 230, 4, 2, 2, 1,  95, "Via Solferino 27",                false, new[] { 0, 1, 2, 3, 8, 9, 11 }),
                ("Brera Çatı Katı Penthouse",           1, 2, 380, 4, 2, 2, 2, 120, "Via Pontaccio 6",                 true,  new[] { 0, 1, 2, 5, 6, 8, 11 }),
                ("Garibaldi Butik Stüdyo",              1, 3, 115, 2, 1, 1, 1,  35, "Corso Garibaldi 44",              false, new[] { 0, 1, 2, 9 }),
                ("Naviglio Grande Kanal Evi",           2, 5, 175, 4, 2, 2, 1,  80, "Alzaia Naviglio Grande 36",       true,  new[] { 0, 1, 2, 6, 8, 10 }),
                ("Darsena Manzaralı Kanal Dairesi",     2, 5, 190, 4, 2, 3, 1,  85, "Ripa di Porta Ticinese 55",       false, new[] { 0, 1, 2, 3, 6, 11 }),
                ("Navigli Bohem Loft",                  2, 1, 160, 3, 1, 2, 1,  70, "Via Vigevano 18",                 false, new[] { 0, 1, 2, 9, 10, 11 }),
                ("Ticinese Ekonomik Stüdyo",            2, 3,  90, 2, 1, 1, 1,  30, "Corso di Porta Ticinese 70",      false, new[] { 0, 2, 8 }),
                ("Gae Aulenti Gökdelen Penthouse",      3, 2, 450, 6, 3, 3, 3, 160, "Piazza Gae Aulenti 4",            true,  new[] { 0, 1, 2, 3, 4, 5, 6, 8, 9, 11 }),
                ("Porta Nuova Modern Loft",             3, 1, 260, 4, 2, 2, 2, 100, "Via Melchiorre Gioia 22",         false, new[] { 0, 1, 2, 3, 4, 5, 9 }),
                ("Bosco Verticale Yakını Aile Evi",     3, 4, 280, 6, 3, 4, 2, 130, "Viale della Liberazione 10",      false, new[] { 0, 1, 2, 3, 4, 5, 7, 10 }),
                ("Isola Yeşil Teraslı Loft",            4, 1, 185, 3, 1, 2, 1,  75, "Via Borsieri 14",                 true,  new[] { 0, 1, 2, 6, 9, 10, 11 }),
                ("Isola Mahalle Stüdyosu",              4, 3,  95, 2, 1, 1, 1,  32, "Via Thaon di Revel 9",            false, new[] { 0, 1, 2, 8 }),
                ("Pastrengo Geniş Aile Dairesi",        4, 4, 210, 5, 2, 3, 1, 105, "Via Pastrengo 16",                false, new[] { 0, 2, 3, 4, 7, 10 }),
                ("Tortona Tasarım Bölgesi Loftu",       5, 1, 220, 4, 2, 2, 1, 110, "Via Tortona 31",                  true,  new[] { 0, 1, 2, 3, 8, 9, 11 }),
                ("Savona Endüstriyel Stüdyo",           5, 3, 105, 2, 1, 1, 1,  40, "Via Savona 52",                   false, new[] { 0, 1, 2, 4, 9 }),
                ("Porta Romana Tarihi Konak Dairesi",   6, 0, 200, 4, 2, 2, 1,  90, "Corso di Porta Romana 63",        false, new[] { 0, 1, 2, 5, 7, 8 }),
                ("Monte Nero Aile Evi",                 6, 4, 230, 6, 3, 4, 2, 125, "Viale Monte Nero 28",             false, new[] { 0, 1, 2, 3, 4, 7, 10 }),
                ("Porta Romana Teraslı Penthouse",      6, 2, 340, 4, 2, 2, 2, 115, "Via Crema 12",                    false, new[] { 0, 1, 2, 5, 6, 8, 11 }),
                ("Città Studi Öğrenci Dostu Stüdyo",    7, 3,  80, 2, 1, 1, 1,  28, "Via Pascoli 33",                  false, new[] { 0, 2, 9 }),
                ("Leonardo Meydanı Aile Dairesi",       7, 4, 170, 5, 2, 3, 1,  95, "Piazza Leonardo da Vinci 7",      false, new[] { 0, 2, 3, 4, 7, 10 })
            };

            var tr = new CultureInfo("tr-TR");
            var houses = new List<House>();

            for (int i = 0; i < data.Length; i++)
            {
                var d = data[i];
                var district = districts[d.D];
                var category = categories[d.C];
                var images = StayImages.ForHouse(i);

                houses.Add(new House
                {
                    HouseId = NewId(),
                    Title = d.Title,
                    Description = $"{district.DistrictName} bölgesinde, {d.Sqm} m² büyüklüğünde {category.CategoryName.ToLower(tr)}. " +
                                  $"{d.Bedrooms} yatak odası, {d.Beds} yatak ve {d.Baths} banyo ile {d.Guests} misafire kadar konaklama sunar.",
                    CategoryId = category.CategoryId,
                    DistrictId = district.DistrictId,
                    AmenityIds = d.A.Select(index => amenities[index].AmenityId).ToList(),
                    Address = $"{d.Address}, 20100 Milano",
                    Latitude = Math.Round(district.Latitude + (_random.NextDouble() - 0.5) * 0.008, 6),
                    Longitude = Math.Round(district.Longitude + (_random.NextDouble() - 0.5) * 0.008, 6),
                    PricePerNight = d.Price,
                    GuestCapacity = d.Guests,
                    BedroomCount = d.Bedrooms,
                    BedCount = d.Beds,
                    BathroomCount = d.Baths,
                    SquareMeters = d.Sqm,
                    ImageUrl = images[0],
                    Images = images,
                    IsPublished = i != 23,          
                    IsFeatured = d.Featured,
                    CreatedDate = _today.AddDays(-_random.Next(200, 500))
                });
            }

            return houses;
        }


        private List<AppUser> CreateAppUsers()
        {
            var data = new (string First, string Last, string Country, string PhoneCode)[]
            {
                ("Ahmet", "Yılmaz", "Türkiye", "+90"), ("Zeynep", "Demir", "Türkiye", "+90"), ("Mehmet", "Şahin", "Türkiye", "+90"),
                ("Elif", "Çelik", "Türkiye", "+90"), ("Can", "Aydın", "Türkiye", "+90"), ("Selin", "Koç", "Türkiye", "+90"),
                ("Marco", "Rossi", "İtalya", "+39"), ("Giulia", "Bianchi", "İtalya", "+39"), ("Luca", "Romano", "İtalya", "+39"),
                ("Francesca", "Ricci", "İtalya", "+39"), ("Lukas", "Müller", "Almanya", "+49"), ("Anna", "Schmidt", "Almanya", "+49"),
                ("Jonas", "Weber", "Almanya", "+49"), ("Camille", "Dubois", "Fransa", "+33"), ("Louis", "Martin", "Fransa", "+33"),
                ("Chloé", "Bernard", "Fransa", "+33"), ("Oliver", "Smith", "İngiltere", "+44"), ("Emily", "Johnson", "İngiltere", "+44"),
                ("Harry", "Brown", "İngiltere", "+44"), ("James", "Miller", "ABD", "+1"), ("Olivia", "Davis", "ABD", "+1"),
                ("Ethan", "Wilson", "ABD", "+1"), ("Lucía", "García", "İspanya", "+34"), ("Pablo", "Fernández", "İspanya", "+34"),
                ("Sanne", "de Vries", "Hollanda", "+31"), ("Daan", "Jansen", "Hollanda", "+31"), ("Noah", "Keller", "İsviçre", "+41"),
                ("Mia", "Huber", "İsviçre", "+41"), ("Yuki", "Tanaka", "Japonya", "+81"), ("Haruto", "Sato", "Japonya", "+81")
            };

            return data.Select((d, i) => new AppUser
            {
                AppUserId = NewId(),
                FirstName = d.First,
                LastName = d.Last,
                Email = $"{ToAscii(d.First)}.{ToAscii(d.Last)}@example.com",   
                PhoneNumber = $"{d.PhoneCode} {_random.Next(100, 999)} {_random.Next(100, 999)} {_random.Next(1000, 9999)}",
                Country = d.Country,
                ProfileImageUrl = $"https://i.pravatar.cc/150?img={i + 1}",
                CreatedDate = _today.AddDays(-_random.Next(30, 540)),
                IsActive = i != 12 && i != 25                                 
            }).ToList();
        }


        private List<Reservation> CreateReservations(List<House> houses, List<AppUser> users)
        {
            var reservations = new List<Reservation>();
            var paymentMethods = new[] { "Kart", "Havale", "Nakit" };

            while (reservations.Count < 50)
            {
                var checkIn = reservations.Count < 8
                    ? _today.AddDays(_random.Next(0, 7))
                    : _today.AddDays(_random.Next(-150, 60));
                var nights = _random.Next(2, 8);
                var checkOut = checkIn.AddDays(nights);
                var house = houses[_random.Next(houses.Count)];
                var overlaps = reservations.Any(r =>
                    r.HouseId == house.HouseId &&
                    r.Status != ReservationStatuses.Cancelled &&
                    checkIn < r.CheckOutDate && checkOut > r.CheckInDate);
                if (overlaps) continue;

                var status = DecideReservationStatus(checkIn, checkOut);

                var pricePerNight = checkIn < _today.AddDays(-30)
                    ? Math.Round(house.PricePerNight * 0.9m, 0)
                    : house.PricePerNight;

                var createdDate = checkIn.AddDays(-_random.Next(3, 45));
                if (createdDate > _today) createdDate = _today;

                reservations.Add(new Reservation
                {
                    ReservationId = NewId(),
                    HouseId = house.HouseId,
                    AppUserId = users[_random.Next(users.Count)].AppUserId,
                    CheckInDate = checkIn,
                    CheckOutDate = checkOut,
                    GuestCount = _random.Next(1, house.GuestCapacity + 1),
                    PricePerNight = pricePerNight,
                    NightCount = nights,
                    TotalPrice = pricePerNight * nights,
                    PaymentMethod = paymentMethods[_random.Next(paymentMethods.Length)],
                    PaymentStatus = DecidePaymentStatus(status),
                    Status = status,
                    CreatedDate = createdDate,
                    CancelledDate = status == ReservationStatuses.Cancelled
                        ? (createdDate.AddDays(2) > _today ? _today : createdDate.AddDays(2))
                        : null
                });
            }

            return reservations;
        }

        private string DecideReservationStatus(DateTime checkIn, DateTime checkOut)
        {
            var roll = _random.Next(100);

            if (checkOut <= _today)                                 
                return roll < 85 ? ReservationStatuses.Completed : ReservationStatuses.Cancelled;

            if (checkIn <= _today)                                 
                return ReservationStatuses.Confirmed;

            return roll < 15 ? ReservationStatuses.Cancelled       
                 : roll < 45 ? ReservationStatuses.Pending
                 : ReservationStatuses.Confirmed;
        }

        private string DecidePaymentStatus(string status) => status switch
        {
            ReservationStatuses.Completed => PaymentStatuses.Paid,
            ReservationStatuses.Confirmed => _random.Next(100) < 70 ? PaymentStatuses.Paid : PaymentStatuses.Unpaid,
            ReservationStatuses.Cancelled => _random.Next(100) < 50 ? PaymentStatuses.Refunded : PaymentStatuses.Unpaid,
            _ => PaymentStatuses.Unpaid
        };


        private List<Review> CreateReviews(List<House> houses, List<AppUser> users)
        {
            var positive = new[]
            {
                "Konum mükemmeldi, her yere yürüyerek ulaştık. Ev fotoğraflardakinden bile güzel.",
                "Çok temiz ve konforlu bir evdi. Ev sahibi her soruya hızlıca cevap verdi.",
                "Milano'da kaldığımız en iyi yer. Mutfak tam donanımlıydı, tekrar geleceğiz.",
                "Sessiz bir sokakta, aydınlık ve ferah bir daire. Kesinlikle tavsiye ederim.",
                "Terastan manzara harikaydı. Akşamları kahvemizi orada içtik.",
                "Giriş süreci çok kolaydı, ev tertemizdi ve yataklar çok rahattı.",
                "Restoranlara ve metroya çok yakın. Fiyatına göre gerçekten çok iyi.",
                "Tasarımı çok şık, detaylar düşünülmüş. İş seyahati için ideal."
            };
            var neutral = new[]
            {
                "Konum iyiydi ama ev biraz küçüktü. Kısa konaklama için yeterli.",
                "Genel olarak memnun kaldık, sadece Wi-Fi zaman zaman yavaşladı.",
                "Ev temizdi fakat gece sokaktan gelen ses biraz rahatsız etti.",
                "Fiyatına göre ortalama bir deneyim. Mutfak eşyaları eksikti.",
                "Güzel bir ev ama asansör olmaması bavullarla zor oldu."
            };
            var negative = new[]
            {
                "Ev ilandaki fotoğraflarla uyuşmuyordu, temizlik yetersizdi.",
                "Klima çalışmadı ve ev sahibine ulaşmak çok zor oldu.",
                "Çok gürültülüydü, uyuyamadık. Fiyatına değmez.",
                "Banyoda su sızıntısı vardı ve havlular eksikti.",
                "Giriş saatinde anahtar teslimi gecikti, bir saat kapıda bekledik."
            };

            var reviews = new List<Review>();

            for (int i = 0; i < 60; i++)
            {

                var house = i < 50 ? houses[i % houses.Count] : houses[_random.Next(houses.Count)];

                var roll = _random.Next(100);
                var rating = roll < 40 ? 5 : roll < 70 ? 4 : roll < 85 ? 3 : roll < 95 ? 2 : 1;
                var pool = rating >= 4 ? positive : rating == 3 ? neutral : negative;
                var statusRoll = _random.Next(100);
                var status = statusRoll < 75 ? ReviewStatuses.Approved : statusRoll < 90 ? ReviewStatuses.Pending : ReviewStatuses.Hidden;

                reviews.Add(new Review
                {
                    ReviewId = NewId(),
                    HouseId = house.HouseId,
                    AppUserId = users[_random.Next(users.Count)].AppUserId,
                    Comment = pool[_random.Next(pool.Length)],
                    Rating = rating,
                    CreatedDate = _today.AddDays(i < 20 ? -_random.Next(0, 30) : -_random.Next(31, 300))
                                        .AddHours(_random.Next(8, 22)),
                    Status = status,
                    IsActive = status != ReviewStatuses.Hidden
                });
            }

            return reviews;
        }

        public async Task MigrateReviewStatusesAsync()
        {
            var reviewCollection = _database.GetCollection<Review>(_settings.ReviewCollectionName);
            var map = new[]
            {
                ("Onaylandı", ReviewStatuses.Approved),
                ("Beklemede", ReviewStatuses.Pending),
                ("Reddedildi", ReviewStatuses.Hidden)
            };

            foreach (var (oldValue, newValue) in map)
            {
                var update = Builders<Review>.Update
                    .Set(x => x.Status, newValue)
                    .Set(x => x.IsActive, newValue != ReviewStatuses.Hidden);
                await reviewCollection.UpdateManyAsync(x => x.Status == oldValue, update);
            }
        }

        public async Task MigrateImagesAsync()
        {
            var houseCollection = _database.GetCollection<House>(_settings.HouseCollectionName);
            var districtCollection = _database.GetCollection<District>(_settings.DistrictCollectionName);

            var houses = await houseCollection.Find(x => true).SortBy(x => x.CreatedDate).ToListAsync();
            for (int i = 0; i < houses.Count; i++)
            {
                var house = houses[i];
                if (!StayImages.IsPlaceholder(house.ImageUrl) && !(house.Images ?? new List<string>()).Any(StayImages.IsPlaceholder))
                    continue;

                var images = StayImages.ForHouse(i);
                house.ImageUrl = images[0];
                house.Images = images;
                var update = Builders<House>.Update.Set(x => x.ImageUrl, images[0]).Set(x => x.Images, images);
                await houseCollection.UpdateOneAsync(x => x.HouseId == house.HouseId, update);
            }

            var districts = await districtCollection.Find(x => true).ToListAsync();
            foreach (var district in districts.Where(d => StayImages.IsPlaceholder(d.ImageUrl)))
            {
                var imageUrl = StayImages.ForDistrict(district.DistrictName)
                               ?? houses.FirstOrDefault(h => h.DistrictId == district.DistrictId)?.ImageUrl
                               ?? "";
                await districtCollection.UpdateOneAsync(x => x.DistrictId == district.DistrictId,
                    Builders<District>.Update.Set(x => x.ImageUrl, imageUrl));
            }
        }

        public async Task MigrateTranslationsAsync()
        {
            var categoryCollection = _database.GetCollection<Category>(_settings.CategoryCollectionName);
            var districtCollection = _database.GetCollection<District>(_settings.DistrictCollectionName);
            var amenityCollection = _database.GetCollection<Amenity>(_settings.AmenityCollectionName);
            var houseCollection = _database.GetCollection<House>(_settings.HouseCollectionName);

            var categories = await categoryCollection.Find(x => true).ToListAsync();
            foreach (var c in categories.Where(c => string.IsNullOrWhiteSpace(c.CategoryNameEn) && ContentTranslations.Categories.ContainsKey(c.CategoryName)))
            {
                var t = ContentTranslations.Categories[c.CategoryName];
                c.CategoryNameEn = t.NameEn;
                c.CategoryNameIt = t.NameIt;
                var update = Builders<Category>.Update.Set(x => x.CategoryNameEn, t.NameEn).Set(x => x.CategoryNameIt, t.NameIt);
                if (string.IsNullOrWhiteSpace(c.DescriptionEn))
                    update = update.Set(x => x.DescriptionEn, t.DescriptionEn).Set(x => x.DescriptionIt, t.DescriptionIt);
                await categoryCollection.UpdateOneAsync(x => x.CategoryId == c.CategoryId, update);
            }

            var districts = await districtCollection.Find(x => true).ToListAsync();
            foreach (var d in districts.Where(d => string.IsNullOrWhiteSpace(d.DescriptionEn) && ContentTranslations.DistrictDescriptions.ContainsKey(d.DistrictName)))
            {
                var t = ContentTranslations.DistrictDescriptions[d.DistrictName];
                await districtCollection.UpdateOneAsync(x => x.DistrictId == d.DistrictId,
                    Builders<District>.Update.Set(x => x.DescriptionEn, t.En).Set(x => x.DescriptionIt, t.It));
            }

            var amenities = await amenityCollection.Find(x => true).ToListAsync();
            foreach (var a in amenities.Where(a => string.IsNullOrWhiteSpace(a.AmenityNameEn) && ContentTranslations.Amenities.ContainsKey(a.AmenityName)))
            {
                var t = ContentTranslations.Amenities[a.AmenityName];
                await amenityCollection.UpdateOneAsync(x => x.AmenityId == a.AmenityId,
                    Builders<Amenity>.Update.Set(x => x.AmenityNameEn, t.En).Set(x => x.AmenityNameIt, t.It));
            }

            var categoryIndex = categories.ToDictionary(x => x.CategoryId);
            var districtIndex = districts.ToDictionary(x => x.DistrictId);
            var houses = await houseCollection.Find(x => true).ToListAsync();
            foreach (var h in houses)
            {
                var update = new List<UpdateDefinition<House>>();
                if (string.IsNullOrWhiteSpace(h.TitleEn) && ContentTranslations.HouseTitles.TryGetValue(h.Title, out var title))
                {
                    update.Add(Builders<House>.Update.Set(x => x.TitleEn, title.En));
                    update.Add(Builders<House>.Update.Set(x => x.TitleIt, title.It));
                }
                if (string.IsNullOrWhiteSpace(h.DescriptionEn)
                    && categoryIndex.TryGetValue(h.CategoryId, out var category)
                    && districtIndex.TryGetValue(h.DistrictId, out var district)
                    && h.Description == ContentTranslations.TurkishHouseDescription(h, district.DistrictName, category.CategoryName))
                {
                    update.Add(Builders<House>.Update.Set(x => x.DescriptionEn,
                        ContentTranslations.EnglishHouseDescription(h, district.DistrictName, category.CategoryNameEn ?? category.CategoryName)));
                    update.Add(Builders<House>.Update.Set(x => x.DescriptionIt,
                        ContentTranslations.ItalianHouseDescription(h, district.DistrictName, category.CategoryNameIt ?? category.CategoryName)));
                }
                if (update.Count > 0)
                    await houseCollection.UpdateOneAsync(x => x.HouseId == h.HouseId, Builders<House>.Update.Combine(update));
            }
        }

        public async Task CreateIndexesAsync()
        {
            var reservations = _database.GetCollection<Reservation>(_settings.ReservationCollectionName);
            await reservations.Indexes.CreateManyAsync(new[]
            {
                new CreateIndexModel<Reservation>(Builders<Reservation>.IndexKeys.Ascending(x => x.HouseId).Ascending(x => x.CheckInDate).Ascending(x => x.CheckOutDate),
                    new CreateIndexOptions { Name = "ix_house_dates" }),
                new CreateIndexModel<Reservation>(Builders<Reservation>.IndexKeys.Ascending(x => x.AppUserId), new CreateIndexOptions { Name = "ix_customer" }),
                new CreateIndexModel<Reservation>(Builders<Reservation>.IndexKeys.Ascending(x => x.Status).Descending(x => x.CheckInDate), new CreateIndexOptions { Name = "ix_status_checkin" })
            });

            var reviews = _database.GetCollection<Review>(_settings.ReviewCollectionName);
            await reviews.Indexes.CreateManyAsync(new[]
            {
                new CreateIndexModel<Review>(Builders<Review>.IndexKeys.Ascending(x => x.HouseId), new CreateIndexOptions { Name = "ix_house" }),
                new CreateIndexModel<Review>(Builders<Review>.IndexKeys.Ascending(x => x.AppUserId), new CreateIndexOptions { Name = "ix_customer" }),
                new CreateIndexModel<Review>(Builders<Review>.IndexKeys.Ascending(x => x.Status).Descending(x => x.CreatedDate), new CreateIndexOptions { Name = "ix_status_created" })
            });

            var houses = _database.GetCollection<House>(_settings.HouseCollectionName);
            await houses.Indexes.CreateManyAsync(new[]
            {
                new CreateIndexModel<House>(Builders<House>.IndexKeys.Ascending(x => x.IsPublished).Ascending(x => x.DistrictId), new CreateIndexOptions { Name = "ix_published_district" }),
                new CreateIndexModel<House>(Builders<House>.IndexKeys.Ascending(x => x.CategoryId), new CreateIndexOptions { Name = "ix_category" }),
                new CreateIndexModel<House>(Builders<House>.IndexKeys.Ascending(x => x.AmenityIds), new CreateIndexOptions { Name = "ix_amenities" })
            });

            var users = _database.GetCollection<AppUser>(_settings.AppUserCollectionName);
            await users.Indexes.CreateOneAsync(new CreateIndexModel<AppUser>(Builders<AppUser>.IndexKeys.Ascending(x => x.Email), new CreateIndexOptions { Name = "ix_email" }));

            var admins = _database.GetCollection<Admin>(_settings.AdminCollectionName);
            await admins.Indexes.CreateOneAsync(new CreateIndexModel<Admin>(Builders<Admin>.IndexKeys.Ascending(x => x.Username), new CreateIndexOptions { Name = "ux_username", Unique = true }));
        }

        private static Admin CreateAdmin()
        {
            var admin = new Admin
            {
                AdminId = NewId(),
                FullName = "Stayora Admin",
                Username = "admin",
                Email = "admin@stayora.local"
            };

            admin.PasswordHash = new PasswordHasher<Admin>().HashPassword(admin, "Admin123!");
            return admin;
        }
        private static string NewId() => ObjectId.GenerateNewId().ToString();

        private static string ToAscii(string text)
        {
            var normalized = text.Replace("ı", "i").Replace("İ", "I").Normalize(NormalizationForm.FormD);
            var chars = normalized.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark);
            return new string(chars.ToArray()).Replace(" ", "").ToLowerInvariant();
        }
    }
}