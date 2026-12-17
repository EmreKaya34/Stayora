using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.AmenityDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Helpers;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class AmenityService : IAmenityService
    {
        private readonly IMongoCollection<Amenity> _amenityCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMapper _mapper;

        public AmenityService(IMongoDatabase database, IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var settings = mongoDbSettings.Value;
            _amenityCollection = database.GetCollection<Amenity>(settings.AmenityCollectionName);
            _houseCollection = database.GetCollection<House>(settings.HouseCollectionName);
            _mapper = mapper;
        }
        private static bool IsValidId(string id) => ObjectId.TryParse(id, out _);

        public async Task<List<ResultAmenityDto>> GetAllAmenitiesAsync()
        {
            var values = (await _amenityCollection.Find(x => true).ToListAsync()).Localize();
            return _mapper.Map<List<ResultAmenityDto>>(values);
        }
        public async Task<List<ResultAmenityWithUsageDto>> GetAllAmenitiesWithUsageAsync()
        {
            var amenities = (await _amenityCollection.Find(x => true).ToListAsync()).Localize();
            var houseAmenityLists = await _houseCollection.Find(x => true).Project(x => x.AmenityIds).ToListAsync();
            var houseCount = houseAmenityLists.Count;
            var usage = houseAmenityLists
                .SelectMany(ids => ids ?? new List<string>())
                .GroupBy(id => id)
                .ToDictionary(g => g.Key, g => g.Count());

            var values = _mapper.Map<List<ResultAmenityWithUsageDto>>(amenities);
            foreach (var item in values)
            {
                item.HouseCount = usage.GetValueOrDefault(item.AmenityId);
                item.UsagePercent = houseCount > 0 ? (int)Math.Round(item.HouseCount * 100.0 / houseCount) : 0;
            }

            return values;
        }

        public async Task<GetByIdAmenityDto> GetByIdAmenityAsync(string id)
        {
            if (!IsValidId(id)) return null;

            var value = await _amenityCollection.Find(x => x.AmenityId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdAmenityDto>(value);
        }

        public async Task CreateAmenityAsync(CreateAmenityDto createAmenityDto)
        {
            var value = _mapper.Map<Amenity>(createAmenityDto);
            await _amenityCollection.InsertOneAsync(value);
        }

        public async Task<bool> UpdateAmenityAsync(UpdateAmenityDto updateAmenityDto)
        {
            if (!IsValidId(updateAmenityDto.AmenityId)) return false;

            var value = _mapper.Map<Amenity>(updateAmenityDto);
            var result = await _amenityCollection.ReplaceOneAsync(x => x.AmenityId == updateAmenityDto.AmenityId, value);
            return result.MatchedCount > 0;
        }

        public async Task<bool> DeleteAmenityAsync(string id)
        {
            if (!IsValidId(id)) return false;
            var inUse = await _houseCollection.Find(x => x.AmenityIds.Contains(id)).AnyAsync();
            if (inUse) return false;

            await _amenityCollection.DeleteOneAsync(x => x.AmenityId == id);
            return true;
        }

        public async Task ToggleActiveAsync(string id)
        {
            if (!IsValidId(id)) return;

            var value = await _amenityCollection.Find(x => x.AmenityId == id).FirstOrDefaultAsync();
            if (value == null) return;

            var update = Builders<Amenity>.Update.Set(x => x.IsActive, !value.IsActive);
            await _amenityCollection.UpdateOneAsync(x => x.AmenityId == id, update);
        }
    }
}