using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.PublicDtos;
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Helpers;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class PublicService : IPublicService
    {
        private const int NewStayDays = 30;

        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMongoCollection<Amenity> _amenityCollection;
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IReservationService _reservationService;

        public PublicService(IMongoDatabase database, IOptions<MongoDbSettings> mongoDbSettings, IReservationService reservationService, IStringLocalizer<SharedResource> localizer)
        {
            var settings = mongoDbSettings.Value;
            _houseCollection = database.GetCollection<House>(settings.HouseCollectionName);
            _categoryCollection = database.GetCollection<Category>(settings.CategoryCollectionName);
            _districtCollection = database.GetCollection<District>(settings.DistrictCollectionName);
            _amenityCollection = database.GetCollection<Amenity>(settings.AmenityCollectionName);
            _reviewCollection = database.GetCollection<Review>(settings.ReviewCollectionName);
            _appUserCollection = database.GetCollection<AppUser>(settings.AppUserCollectionName);
            _reservationCollection = database.GetCollection<Reservation>(settings.ReservationCollectionName);
            _reservationService = reservationService;
            _localizer = localizer;
        }

        public async Task<List<PublicStayDto>> GetPublishedStaysAsync()
        {
            var houses = (await _houseCollection.Find(x => x.IsPublished).ToListAsync()).Localize();
            var categories = (await _categoryCollection.Find(x => true).ToListAsync()).Localize().ToDictionary(x => x.CategoryId);
            var districts = (await _districtCollection.Find(x => true).ToListAsync()).Localize().ToDictionary(x => x.DistrictId);
            var amenities = (await _amenityCollection.Find(x => x.IsActive).ToListAsync()).Localize().ToDictionary(x => x.AmenityId);
            var ratings = (await _reviewCollection.Find(x => x.Status == ReviewStatuses.Approved).ToListAsync())
                .GroupBy(x => x.HouseId ?? "")
                .ToDictionary(g => g.Key, g => (Average: g.Average(r => r.Rating), Count: g.Count()));
            var today = DateTime.UtcNow.Date;

            return houses.Select(h =>
            {
                categories.TryGetValue(h.CategoryId ?? "", out var category);
                districts.TryGetValue(h.DistrictId ?? "", out var district);
                ratings.TryGetValue(h.HouseId, out var rating);
                var images = (h.Images ?? new List<string>()).Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
                if (!images.Any() && !string.IsNullOrWhiteSpace(h.ImageUrl)) images.Add(h.ImageUrl);
                var amenityIds = (h.AmenityIds ?? new List<string>()).Where(amenities.ContainsKey).ToList();
                var isFavorite = rating.Count >= 2 && rating.Average >= 4.5;
                var isNew = (today - h.CreatedDate.Date).TotalDays <= NewStayDays;

                return new PublicStayDto
                {
                    HouseId = h.HouseId,
                    Title = h.Title,
                    Description = h.Description,
                    Address = h.Address,
                    DistrictId = h.DistrictId,
                    DistrictName = district?.DistrictName ?? "Milano",
                    CategoryId = h.CategoryId,
                    CategoryName = category?.CategoryName ?? "Konaklama",
                    CategoryIcon = category?.Icon,
                    PricePerNight = h.PricePerNight,
                    Rating = rating.Count > 0 ? Math.Round(rating.Average, 2) : 0,
                    ReviewCount = rating.Count,
                    GuestCapacity = h.GuestCapacity,
                    BedroomCount = h.BedroomCount,
                    BedCount = h.BedCount,
                    BathroomCount = h.BathroomCount,
                    SquareMeters = h.SquareMeters,
                    Latitude = h.Latitude,
                    Longitude = h.Longitude,
                    AmenityIds = amenityIds,
                    AmenityNames = amenityIds.Select(id => amenities[id].AmenityName).ToList(),
                    Images = images,
                    IsFeatured = h.IsFeatured,
                    IsGuestFavorite = isFavorite,
                    Badge = isFavorite ? "Misafirlerin Favorisi" : h.IsFeatured ? "Öne Çıkan" : isNew ? "Yeni" : null,
                    CreatedDate = h.CreatedDate
                };
            }).ToList();
        }

        public async Task<PublicListingDto> GetListingAsync()
        {
            var stays = await GetPublishedStaysAsync();
            var stayIds = stays.Select(x => x.HouseId).ToList();
            var today = DateTime.UtcNow.Date;

            var booked = await _reservationCollection
                .Find(x => stayIds.Contains(x.HouseId) && x.Status != ReservationStatuses.Cancelled && x.CheckOutDate > today)
                .Project(x => new PublicBookedRangeDto { HouseId = x.HouseId, CheckInDate = x.CheckInDate, CheckOutDate = x.CheckOutDate })
                .ToListAsync();

            var amenityNames = (await _amenityCollection.Find(x => x.IsActive).SortBy(x => x.AmenityName).ToListAsync()).Localize()
                .Select(x => x.AmenityName)
                .Where(name => stays.Any(s => s.AmenityNames.Contains(name)))
                .OrderBy(name => name)
                .ToList();

            return new PublicListingDto
            {
                Stays = stays,
                DistrictNames = stays.Select(x => x.DistrictName).Distinct().OrderBy(x => x).ToList(),
                CategoryNames = stays.Select(x => x.CategoryName).Distinct().OrderBy(x => x).ToList(),
                AmenityNames = amenityNames,
                BookedRanges = booked,
                MinPrice = stays.Any() ? stays.Min(x => x.PricePerNight) : 0,
                MaxPrice = stays.Any() ? stays.Max(x => x.PricePerNight) : 0
            };
        }

        public async Task<PublicStayDetailDto?> GetStayDetailAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _)) return null;

            var stays = await GetPublishedStaysAsync();
            var stay = stays.FirstOrDefault(x => x.HouseId == id);
            if (stay == null) return null;

            var category = (await _categoryCollection.Find(x => x.CategoryId == stay.CategoryId).FirstOrDefaultAsync())?.Localize();
            var district = (await _districtCollection.Find(x => x.DistrictId == stay.DistrictId).FirstOrDefaultAsync())?.Localize();
            var amenities = (await _amenityCollection.Find(x => stay.AmenityIds.Contains(x.AmenityId)).ToListAsync()).Localize();

            var reviews = await _reviewCollection
                .Find(x => x.HouseId == id && x.Status == ReviewStatuses.Approved)
                .SortByDescending(x => x.CreatedDate)
                .ToListAsync();
            var userIds = reviews.Select(r => r.AppUserId).Distinct().ToList();
            var users = (await _appUserCollection.Find(x => userIds.Contains(x.AppUserId)).ToListAsync()).ToDictionary(x => x.AppUserId);

            var today = DateTime.UtcNow.Date;
            var booked = await _reservationCollection
                .Find(x => x.HouseId == id && x.Status != ReservationStatuses.Cancelled && x.CheckOutDate > today)
                .Project(x => new PublicBookedRangeDto { HouseId = x.HouseId, CheckInDate = x.CheckInDate, CheckOutDate = x.CheckOutDate })
                .ToListAsync();

            var similar = stays
                .Where(x => x.HouseId != id && (x.DistrictId == stay.DistrictId || x.CategoryId == stay.CategoryId))
                .OrderByDescending(x => (x.DistrictId == stay.DistrictId ? 1 : 0) + (x.CategoryId == stay.CategoryId ? 1 : 0))
                .ThenByDescending(x => x.Rating)
                .Take(4)
                .ToList();

            return new PublicStayDetailDto
            {
                Stay = stay,
                CategoryDescription = category?.Description,
                DistrictDescription = district?.Description,
                Amenities = stay.AmenityIds
                    .Select(aid => amenities.FirstOrDefault(a => a.AmenityId == aid))
                    .Where(a => a != null)
                    .Select(a => new PublicAmenityDto { Name = a!.AmenityName, Icon = a.Icon })
                    .ToList(),
                Reviews = reviews.Select(r =>
                {
                    users.TryGetValue(r.AppUserId ?? "", out var user);
                    return new PublicReviewDto
                    {
                        ReviewId = r.ReviewId,
                        HouseId = r.HouseId,
                        HouseTitle = stay.Title,
                        DistrictName = stay.DistrictName,
                        CustomerName = user?.FirstName ?? "Misafir",
                        CustomerCountry = user?.Country,
                        Rating = r.Rating,
                        Comment = r.Comment,
                        CreatedDate = r.CreatedDate
                    };
                }).ToList(),
                Similar = similar,
                BookedRanges = booked
            };
        }

        public async Task<Dictionary<string, string>> CreateBookingRequestAsync(string houseId, PublicBookingRequestDto dto)
        {
            var house = ObjectId.TryParse(houseId, out _)
                ? await _houseCollection.Find(x => x.HouseId == houseId && x.IsPublished).FirstOrDefaultAsync()
                : null;
            if (house == null)
                return new Dictionary<string, string> { [""] = _localizer["Konaklama bulunamadı."] };

            var email = dto.Email.Trim().ToLowerInvariant();
            var customer = await _appUserCollection.Find(x => x.Email.ToLower() == email).FirstOrDefaultAsync();
            if (customer != null && !customer.IsActive)
                return new Dictionary<string, string> { [nameof(dto.Email)] = _localizer["Bu e-posta adresiyle talep oluşturulamıyor. Lütfen bizimle iletişime geçin."] };

            var reservation = new CreateReservationDto
            {
                HouseId = houseId,
                AppUserId = customer?.AppUserId,
                CheckInDate = dto.CheckInDate,
                CheckOutDate = dto.CheckOutDate,
                GuestCount = dto.GuestCount,
                PaymentMethod = dto.PaymentMethod,
                PaymentStatus = PaymentStatuses.Unpaid,
                Status = ReservationStatuses.Pending,
                Note = string.IsNullOrWhiteSpace(dto.Note) ? "Web sitesinden gelen talep." : $"Web sitesinden gelen talep: {dto.Note.Trim()}"
            };

            var errors = await _reservationService.ValidateReservationAsync(reservation);
            errors.Remove(nameof(reservation.AppUserId));
            if (errors.Any()) return errors;

            if (customer == null)
            {
                customer = new AppUser
                {
                    FirstName = dto.FirstName.Trim(),
                    LastName = dto.LastName.Trim(),
                    Email = email,
                    PhoneNumber = dto.PhoneNumber?.Trim(),
                    Country = dto.Country.Trim(),
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                };
                await _appUserCollection.InsertOneAsync(customer);
            }

            reservation.AppUserId = customer.AppUserId;
            return await _reservationService.CreateReservationAsync(reservation);
        }

        public async Task<PublicHomeDto> GetHomeAsync()
        {
            var stays = await GetPublishedStaysAsync();
            var districts = (await _districtCollection.Find(x => x.IsActive).ToListAsync()).Localize();
            var categories = (await _categoryCollection.Find(x => x.IsActive).ToListAsync()).Localize();
            var stayIds = stays.Select(x => x.HouseId).ToHashSet();

            var dto = new PublicHomeDto { Stays = stays };

            dto.Districts = districts
                .Select(d =>
                {
                    var own = stays.Where(s => s.DistrictId == d.DistrictId).ToList();
                    return new PublicDistrictDto
                    {
                        DistrictId = d.DistrictId,
                        DistrictName = d.DistrictName,
                        Description = d.Description,
                        ImageUrl = string.IsNullOrWhiteSpace(d.ImageUrl) ? own.SelectMany(s => s.Images).FirstOrDefault() : d.ImageUrl,
                        IsShowcase = d.IsShowcase,
                        StayCount = own.Count,
                        AveragePrice = own.Any() ? Math.Round(own.Average(s => s.PricePerNight), 0) : 0
                    };
                })
                .Where(d => d.StayCount > 0)
                .OrderByDescending(d => d.IsShowcase).ThenByDescending(d => d.StayCount)
                .ToList();

            dto.Categories = categories
                .Select(c =>
                {
                    var own = stays.Where(s => s.CategoryId == c.CategoryId).ToList();
                    return new PublicCategoryDto
                    {
                        CategoryId = c.CategoryId,
                        CategoryName = c.CategoryName,
                        Description = c.Description,
                        Icon = c.Icon,
                        IsShowcase = c.IsShowcase,
                        StayCount = own.Count,
                        ImageUrl = own.OrderByDescending(s => s.IsFeatured).ThenByDescending(s => s.Rating).SelectMany(s => s.Images).FirstOrDefault()
                    };
                })
                .Where(c => c.StayCount > 0)
                .OrderByDescending(c => c.IsShowcase).ThenByDescending(c => c.StayCount)
                .ToList();

            var reviews = await _reviewCollection
                .Find(x => x.Status == ReviewStatuses.Approved && x.Rating >= 4)
                .SortByDescending(x => x.CreatedDate)
                .ToListAsync();
            reviews = reviews.Where(r => stayIds.Contains(r.HouseId ?? "") && !string.IsNullOrWhiteSpace(r.Comment)).Take(6).ToList();
            var userIds = reviews.Select(r => r.AppUserId).Distinct().ToList();
            var users = (await _appUserCollection.Find(x => userIds.Contains(x.AppUserId)).ToListAsync()).ToDictionary(x => x.AppUserId);
            var stayIndex = stays.ToDictionary(x => x.HouseId);

            dto.Reviews = reviews.Select(r =>
            {
                users.TryGetValue(r.AppUserId ?? "", out var user);
                var stay = stayIndex[r.HouseId];
                return new PublicReviewDto
                {
                    ReviewId = r.ReviewId,
                    HouseId = r.HouseId,
                    HouseTitle = stay.Title,
                    DistrictName = stay.DistrictName,
                    CustomerName = user != null ? $"{user.FirstName} {user.LastName?.FirstOrDefault()}." : "Misafir",
                    CustomerCountry = user?.Country,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedDate = r.CreatedDate
                };
            }).ToList();

            return dto;
        }
    }
}
