using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.CategoryDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Helpers;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class CategoryService : ICategoryService
    {
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMapper _mapper;
        public CategoryService(IMongoDatabase database, IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var settings = mongoDbSettings.Value;
            _categoryCollection = database.GetCollection<Category>(settings.CategoryCollectionName);
            _houseCollection = database.GetCollection<House>(settings.HouseCollectionName);
            _mapper = mapper;
        }

        private static bool IsValidId(string id) => ObjectId.TryParse(id, out _);

        public async Task<List<ResultCategoryDto>> GetAllCategoriesAsync()
        {
            var values = (await _categoryCollection.Find(x => true).ToListAsync()).Localize();
            return _mapper.Map<List<ResultCategoryDto>>(values);
        }
        public async Task<List<ResultCategoryWithStatsDto>> GetAllCategoriesWithStatsAsync()
        {
            var categories = (await _categoryCollection.Find(x => true).ToListAsync()).Localize();
            var houses = (await _houseCollection.Find(x => true).ToListAsync()).Localize();

            var values = _mapper.Map<List<ResultCategoryWithStatsDto>>(categories);
            foreach (var item in values)
            {
                var categoryHouses = houses.Where(h => h.CategoryId == item.CategoryId).ToList();
                item.HouseCount = categoryHouses.Count;
                item.AveragePrice = categoryHouses.Any() ? Math.Round(categoryHouses.Average(h => h.PricePerNight), 0) : 0;
            }

            return values;
        }

        public async Task<GetByIdCategoryDto> GetByIdCategoryAsync(string id)
        {
            if (!IsValidId(id)) return null;

            var value = await _categoryCollection.Find(x => x.CategoryId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdCategoryDto>(value);
        }

        public async Task CreateCategoryAsync(CreateCategoryDto createCategoryDto)
        {
            var value = _mapper.Map<Category>(createCategoryDto);
            await _categoryCollection.InsertOneAsync(value);
        }

        public async Task<bool> UpdateCategoryAsync(UpdateCategoryDto updateCategoryDto)
        {
            if (!IsValidId(updateCategoryDto.CategoryId)) return false;

            var value = _mapper.Map<Category>(updateCategoryDto);
            var result = await _categoryCollection.ReplaceOneAsync(x => x.CategoryId == updateCategoryDto.CategoryId, value);
            return result.MatchedCount > 0;
        }

        public async Task<bool> DeleteCategoryAsync(string id)
        {
            if (!IsValidId(id)) return false;
            var hasHouses = await _houseCollection.Find(x => x.CategoryId == id).AnyAsync();
            if (hasHouses) return false;

            await _categoryCollection.DeleteOneAsync(x => x.CategoryId == id);
            return true;
        }

        public async Task ToggleActiveAsync(string id)
        {
            if (!IsValidId(id)) return;

            var value = await _categoryCollection.Find(x => x.CategoryId == id).FirstOrDefaultAsync();
            if (value == null) return;

            var update = Builders<Category>.Update.Set(x => x.IsActive, !value.IsActive);
            await _categoryCollection.UpdateOneAsync(x => x.CategoryId == id, update);
        }

        public async Task ToggleShowcaseAsync(string id)
        {
            if (!IsValidId(id)) return;

            var value = await _categoryCollection.Find(x => x.CategoryId == id).FirstOrDefaultAsync();
            if (value == null) return;

            var update = Builders<Category>.Update.Set(x => x.IsShowcase, !value.IsShowcase);
            await _categoryCollection.UpdateOneAsync(x => x.CategoryId == id, update);
        }
    }
}