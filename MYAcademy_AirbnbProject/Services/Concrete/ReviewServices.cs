using Microsoft.Extensions.Localization;
using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Helpers;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class ReviewServices : IReviewService
    {
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public ReviewServices(IMongoDatabase database, IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper, IStringLocalizer<SharedResource> localizer)
        {
            var settings = mongoDbSettings.Value;
            _reviewCollection = database.GetCollection<Review>(settings.ReviewCollectionName);
            _appUserCollection = database.GetCollection<AppUser>(settings.AppUserCollectionName);
            _houseCollection = database.GetCollection<House>(settings.HouseCollectionName);
            _districtCollection = database.GetCollection<District>(settings.DistrictCollectionName);
            _mapper = mapper;
            _localizer = localizer;
        }
        private static bool IsValidId(string id) => ObjectId.TryParse(id, out _);

        public async Task<List<ResultReviewDto>> GetAllReviewsAsync()
        {
            var values = await _reviewCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultReviewDto>>(values);
        }
        public async Task<List<ResultReviewWithDetailsDto>> GetAllReviewsWithDetailsAsync()
        {
            var reviews = await _reviewCollection.Find(x => true).SortByDescending(x => x.CreatedDate).ToListAsync();
            var houses = (await _houseCollection.Find(x => true).ToListAsync()).Localize().ToDictionary(x => x.HouseId);
            var districts = (await _districtCollection.Find(x => true).ToListAsync()).Localize().ToDictionary(x => x.DistrictId);
            var users = (await _appUserCollection.Find(x => true).ToListAsync()).ToDictionary(x => x.AppUserId);

            return reviews.Select(r =>
            {
                houses.TryGetValue(r.HouseId ?? "", out var house);
                users.TryGetValue(r.AppUserId ?? "", out var user);
                District? district = null;
                if (house != null) districts.TryGetValue(house.DistrictId ?? "", out district);

                return new ResultReviewWithDetailsDto
                {
                    ReviewId = r.ReviewId,
                    Comment = r.Comment,
                    Rating = r.Rating,
                    CreatedDate = r.CreatedDate,
                    Status = ReviewStatuses.Normalize(r.Status),
                    HouseId = r.HouseId,
                    HouseTitle = house?.Title ?? _localizer["Silinmiş konaklama"].Value,
                    HouseImageUrl = house?.ImageUrl,
                    DistrictName = district?.DistrictName ?? "—",
                    AppUserId = r.AppUserId,
                    CustomerName = user != null ? $"{user.FirstName} {user.LastName}" : _localizer["Silinmiş müşteri"].Value,
                    CustomerCountry = user?.Country,
                    CustomerImageUrl = user?.ProfileImageUrl
                };
            }).ToList();
        }

        public async Task<GetByIdReviewDto> GetByIdReviewAsync(string id)
        {
            if (!IsValidId(id)) return null;

            var value = await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdReviewDto>(value);
        }

        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var value = _mapper.Map<Review>(createReviewDto);
            value.Status = ReviewStatuses.Normalize(createReviewDto.Status);
            value.IsActive = value.Status != ReviewStatuses.Hidden;
            value.CreatedDate = createReviewDto.CreatedDate.HasValue
                ? DateTime.SpecifyKind(createReviewDto.CreatedDate.Value, DateTimeKind.Local).ToUniversalTime()
                : DateTime.UtcNow;
            await _reviewCollection.InsertOneAsync(value);
        }

        public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            if (!IsValidId(updateReviewDto.ReviewId)) return;

            var value = _mapper.Map<Review>(updateReviewDto);
            value.Status = ReviewStatuses.Normalize(updateReviewDto.Status);
            value.IsActive = value.Status != ReviewStatuses.Hidden;
            await _reviewCollection.ReplaceOneAsync(x => x.ReviewId == updateReviewDto.ReviewId, value);
        }

        public async Task<bool> SetStatusAsync(string id, string status)
        {
            if (!IsValidId(id) || !ReviewStatuses.All.Contains(status)) return false;

            var update = Builders<Review>.Update
                .Set(x => x.Status, status)
                .Set(x => x.IsActive, status != ReviewStatuses.Hidden);
            var result = await _reviewCollection.UpdateOneAsync(x => x.ReviewId == id, update);
            return result.MatchedCount > 0;
        }

        public async Task<bool> DeleteReviewAsync(string id)
        {
            if (!IsValidId(id)) return false;

            var result = await _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
            return result.DeletedCount > 0;
        }

        public async Task<double> GetAverageRatingAsync()
        {
            var values = await _reviewCollection.Find(x => x.Status == ReviewStatuses.Approved).ToListAsync();
            if (!values.Any()) return 0;
            return Math.Round(values.Average(x => x.Rating), 1);
        }

        public async Task<long> GetPublishedReviewCountAsync()
        {
            return await _reviewCollection.CountDocumentsAsync(x => x.Status == ReviewStatuses.Approved);
        }

        public async Task<long> GetTotalReviewCountAsync()
        {
            return await _reviewCollection.CountDocumentsAsync(x => true);
        }

        public async Task<long> GetLast30DaysReviewCountAsync()
        {
            var last30Days = DateTime.UtcNow.AddDays(-30);
            return await _reviewCollection.CountDocumentsAsync(x => x.CreatedDate >= last30Days);
        }
        public async Task<List<ResultReviewWithAppUserDto>> GetAllReviewsWithAppUserAsync()
        {
            var reviews = await _reviewCollection.Find(x => true).ToListAsync();

            var userIds = reviews.Select(x => x.AppUserId).Where(x => ObjectId.TryParse(x, out _)).Distinct().ToList();

            var users = await _appUserCollection.Find(x => userIds.Contains(x.AppUserId)).ToListAsync();

            var values = _mapper.Map<List<ResultReviewWithAppUserDto>>(reviews);

            foreach (var item in values)
            {
                var user = users.FirstOrDefault(x => x.AppUserId == item.AppUserId);

                item.FirstName = user?.FirstName;
                item.LastName = user?.LastName;
            }

            return values;
        }
    }
}