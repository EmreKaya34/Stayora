using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.DistrictDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Helpers;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;
using MongoDB.Bson;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class DistrictService : IDistrictService
    {
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMapper _mapper;

        public DistrictService(IMongoDatabase database, IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var settings = mongoDbSettings.Value;
            _districtCollection = database.GetCollection<District>(settings.DistrictCollectionName);
            _houseCollection = database.GetCollection<House>(settings.HouseCollectionName);
            _reservationCollection = database.GetCollection<Reservation>(settings.ReservationCollectionName);
            _reviewCollection = database.GetCollection<Review>(settings.ReviewCollectionName);
            _mapper = mapper;
        }

        public async Task<List<ResultDistrictDto>> GetAllDistrictsAsync()
        {
            var values = (await _districtCollection.Find(x => true).ToListAsync()).Localize();
            return _mapper.Map<List<ResultDistrictDto>>(values);
        }

        public async Task<List<ResultDistrictWithStatsDto>> GetAllDistrictsWithStatsAsync()
        {
            var districts = (await _districtCollection.Find(x => true).ToListAsync()).Localize();
            var houses = (await _houseCollection.Find(x => true).ToListAsync()).Localize();
            var reservations = await _reservationCollection.Find(x => x.Status != ReservationStatuses.Cancelled).ToListAsync();
            var reviews = await _reviewCollection.Find(x => x.Status == ReviewStatuses.Approved).ToListAsync();

            var values = _mapper.Map<List<ResultDistrictWithStatsDto>>(districts);

            foreach (var item in values)
            {
                var districtHouses = houses.Where(h => h.DistrictId == item.DistrictId).ToList();
                var houseIds = districtHouses.Select(h => h.HouseId).ToHashSet();
                var districtReservations = reservations.Where(r => houseIds.Contains(r.HouseId)).ToList();
                var ratings = reviews.Where(r => houseIds.Contains(r.HouseId)).Select(r => r.Rating).ToList();

                item.HouseCount = districtHouses.Count;
                item.AveragePrice = districtHouses.Any() ? Math.Round(districtHouses.Average(h => h.PricePerNight), 0) : 0;
                item.ReservationCount = districtReservations.Count;
                item.Revenue = districtReservations.Where(r => r.PaymentStatus == PaymentStatuses.Paid).Sum(r => r.TotalPrice);
                item.AverageRating = ratings.Any() ? Math.Round(ratings.Average(), 1) : 0;
                item.ReviewCount = ratings.Count;
            }

            return values;
        }
        private static bool IsValidId(string id) => ObjectId.TryParse(id, out _);
        public async Task<GetByIdDistrictDto> GetByIdDistrictAsync(string id)
        {
            if (!IsValidId(id)) return null;
            var value = await _districtCollection.Find(x => x.DistrictId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdDistrictDto>(value);
        }

        public async Task CreateDistrictAsync(CreateDistrictDto createDistrictDto)
        {
            var value = _mapper.Map<District>(createDistrictDto);
            await _districtCollection.InsertOneAsync(value);
        }

        public async Task<bool> UpdateDistrictAsync(UpdateDistrictDto updateDistrictDto)
        {
            if (!IsValidId(updateDistrictDto.DistrictId)) return false;

            var value = _mapper.Map<District>(updateDistrictDto);
            var result = await _districtCollection.ReplaceOneAsync(x => x.DistrictId == updateDistrictDto.DistrictId, value);
            return result.MatchedCount > 0;

        }

        public async Task<bool> DeleteDistrictAsync(string id)
        {
            if (!IsValidId(id)) return false;
            var hasHouses = await _houseCollection.Find(x => x.DistrictId == id).AnyAsync();
            if (hasHouses) return false;

            await _districtCollection.DeleteOneAsync(x => x.DistrictId == id);
            return true;
        }

        public async Task ToggleShowcaseAsync(string id)
        {
            if (!IsValidId(id)) return;
            var value = await _districtCollection.Find(x => x.DistrictId == id).FirstOrDefaultAsync();
            if (value == null) return;

            var update = Builders<District>.Update.Set(x => x.IsShowcase, !value.IsShowcase);
            await _districtCollection.UpdateOneAsync(x => x.DistrictId == id, update);
        }

        public async Task ToggleActiveAsync(string id)
        {
            if (!IsValidId(id)) return;

            var value = await _districtCollection.Find(x => x.DistrictId == id).FirstOrDefaultAsync();
            if (value == null) return;

            var update = Builders<District>.Update.Set(x => x.IsActive, !value.IsActive);
            await _districtCollection.UpdateOneAsync(x => x.DistrictId == id, update);
        }
    }
}