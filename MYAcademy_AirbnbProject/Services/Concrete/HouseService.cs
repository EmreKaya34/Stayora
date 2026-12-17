using Microsoft.Extensions.Localization;
using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Helpers;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class HouseService : IHouseService
    {
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMongoCollection<Amenity> _amenityCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public HouseService(IMongoDatabase database, IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper, IStringLocalizer<SharedResource> localizer)
        {
            var settings = mongoDbSettings.Value;
            _houseCollection = database.GetCollection<House>(settings.HouseCollectionName);
            _categoryCollection = database.GetCollection<Category>(settings.CategoryCollectionName);
            _districtCollection = database.GetCollection<District>(settings.DistrictCollectionName);
            _amenityCollection = database.GetCollection<Amenity>(settings.AmenityCollectionName);
            _reservationCollection = database.GetCollection<Reservation>(settings.ReservationCollectionName);
            _reviewCollection = database.GetCollection<Review>(settings.ReviewCollectionName);
            _mapper = mapper;
            _localizer = localizer;
        }

        private static bool IsValidId(string id) => ObjectId.TryParse(id, out _);
        private static List<string> CleanImages(IEnumerable<string>? images) =>
            (images ?? Enumerable.Empty<string>())
                .SelectMany(x => (x ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                .Where(x => Uri.TryCreate(x, UriKind.Absolute, out var u) && (u.Scheme == "http" || u.Scheme == "https"))
                .Distinct()
                .Take(12)
                .ToList();
        private static void NormalizeHouse(House house)
        {
            house.Images = CleanImages(house.Images);
            house.AmenityIds = (house.AmenityIds ?? new List<string>()).Where(IsValidId).Distinct().ToList();
            if (string.IsNullOrWhiteSpace(house.ImageUrl) && house.Images.Any())
                house.ImageUrl = house.Images[0];
        }

        public async Task<List<ResultHouseDto>> GetAllHousesAsync()
        {
            var values = (await _houseCollection.Find(x => true).ToListAsync()).Localize();
            return _mapper.Map<List<ResultHouseDto>>(values);
        }
        public async Task<List<ResultHouseWithDetailsDto>> GetAllHousesWithDetailsAsync()
        {
            var houses = (await _houseCollection.Find(x => true).SortByDescending(x => x.CreatedDate).ToListAsync()).Localize();
            var categories = (await _categoryCollection.Find(x => true).ToListAsync()).Localize().ToDictionary(x => x.CategoryId);
            var districts = (await _districtCollection.Find(x => true).ToListAsync()).Localize().ToDictionary(x => x.DistrictId);
            var amenities = (await _amenityCollection.Find(x => true).ToListAsync()).Localize().ToDictionary(x => x.AmenityId);
            var reservations = await _reservationCollection.Find(x => x.Status != ReservationStatuses.Cancelled).ToListAsync();
            var reviews = await _reviewCollection.Find(x => x.Status == ReviewStatuses.Approved).ToListAsync();

            var result = new List<ResultHouseWithDetailsDto>();
            foreach (var house in houses)
            {
                categories.TryGetValue(house.CategoryId ?? "", out var category);
                districts.TryGetValue(house.DistrictId ?? "", out var district);

                var houseReservations = reservations.Where(r => r.HouseId == house.HouseId).ToList();
                var ratings = reviews.Where(r => r.HouseId == house.HouseId).Select(r => r.Rating).ToList();

                result.Add(new ResultHouseWithDetailsDto
                {
                    HouseId = house.HouseId,
                    Title = house.Title,
                    Address = house.Address,
                    PricePerNight = house.PricePerNight,
                    GuestCapacity = house.GuestCapacity,
                    BedroomCount = house.BedroomCount,
                    BedCount = house.BedCount,
                    BathroomCount = house.BathroomCount,
                    SquareMeters = house.SquareMeters,
                    ImageUrl = house.ImageUrl,
                    ImageCount = house.Images?.Count ?? 0,
                    IsPublished = house.IsPublished,
                    IsFeatured = house.IsFeatured,
                    CreatedDate = house.CreatedDate,

                    CategoryId = house.CategoryId,
                    CategoryName = category?.CategoryName ?? _localizer["Silinmiş kategori"].Value,
                    CategoryIcon = category?.Icon,
                    DistrictId = house.DistrictId,
                    DistrictName = district?.DistrictName ?? _localizer["Silinmiş bölge"].Value,
                    AmenityNames = (house.AmenityIds ?? new List<string>())
                        .Where(id => amenities.ContainsKey(id))
                        .Select(id => amenities[id].AmenityName)
                        .ToList(),

                    ReservationCount = houseReservations.Count,
                    Revenue = houseReservations.Where(r => r.PaymentStatus == PaymentStatuses.Paid).Sum(r => r.TotalPrice),
                    AverageRating = ratings.Any() ? Math.Round(ratings.Average(), 1) : 0,
                    ReviewCount = ratings.Count
                });
            }

            return result;
        }

        public async Task<GetByIdHouseDto> GetByIdHouseAsync(string id)
        {
            if (!IsValidId(id)) return null;

            var value = await _houseCollection.Find(x => x.HouseId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdHouseDto>(value);
        }

        public async Task CreateHouseAsync(CreateHouseDto createHouseDto)
        {
            var value = _mapper.Map<House>(createHouseDto);
            NormalizeHouse(value);
            await _houseCollection.InsertOneAsync(value);
        }

        public async Task<bool> UpdateHouseAsync(UpdateHouseDto updateHouseDto)
        {
            if (!IsValidId(updateHouseDto.HouseId)) return false;

            var existing = await _houseCollection.Find(x => x.HouseId == updateHouseDto.HouseId).FirstOrDefaultAsync();
            if (existing == null) return false;

            var value = _mapper.Map<House>(updateHouseDto);
            NormalizeHouse(value);
            value.CreatedDate = existing.CreatedDate; 

            await _houseCollection.ReplaceOneAsync(x => x.HouseId == updateHouseDto.HouseId, value);
            return true;
        }

        public async Task<bool> DeleteHouseAsync(string id)
        {
            if (!IsValidId(id)) return false;
            var hasReservations = await _reservationCollection.Find(x => x.HouseId == id).AnyAsync();
            var hasReviews = await _reviewCollection.Find(x => x.HouseId == id).AnyAsync();
            if (hasReservations || hasReviews) return false;

            var result = await _houseCollection.DeleteOneAsync(x => x.HouseId == id);
            return result.DeletedCount > 0;
        }

        public async Task TogglePublishedAsync(string id)
        {
            if (!IsValidId(id)) return;

            var value = await _houseCollection.Find(x => x.HouseId == id).FirstOrDefaultAsync();
            if (value == null) return;

            var update = Builders<House>.Update.Set(x => x.IsPublished, !value.IsPublished);
            await _houseCollection.UpdateOneAsync(x => x.HouseId == id, update);
        }

        public async Task ToggleFeaturedAsync(string id)
        {
            if (!IsValidId(id)) return;

            var value = await _houseCollection.Find(x => x.HouseId == id).FirstOrDefaultAsync();
            if (value == null) return;

            var update = Builders<House>.Update.Set(x => x.IsFeatured, !value.IsFeatured);
            await _houseCollection.UpdateOneAsync(x => x.HouseId == id, update);
        }
    }
}
