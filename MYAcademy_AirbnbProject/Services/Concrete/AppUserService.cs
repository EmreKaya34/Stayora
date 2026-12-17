using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.AppUserDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Helpers;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class AppUserService : IAppUserService
    {
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMapper _mapper;

        public AppUserService(IMongoDatabase database, IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var settings = mongoDbSettings.Value;
            _appUserCollection = database.GetCollection<AppUser>(settings.AppUserCollectionName);
            _reservationCollection = database.GetCollection<Reservation>(settings.ReservationCollectionName);
            _reviewCollection = database.GetCollection<Review>(settings.ReviewCollectionName);
            _mapper = mapper;
        }

        private static bool IsValidId(string id) => ObjectId.TryParse(id, out _);

        public async Task<List<ResultAppUserDto>> GetAllAppUsersAsync()
        {
            var values = await _appUserCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultAppUserDto>>(values);
        }

        public async Task<List<ResultCustomerWithStatsDto>> GetAllCustomersWithStatsAsync()
        {
            var users = await _appUserCollection.Find(x => true).SortByDescending(x => x.CreatedDate).ToListAsync();
            var reservations = await _reservationCollection.Find(x => true).ToListAsync();
            var today = DateTime.UtcNow.Date;

            var values = _mapper.Map<List<ResultCustomerWithStatsDto>>(users);
            foreach (var item in values)
            {
                var userReservations = reservations.Where(r => r.AppUserId == item.AppUserId).ToList();
                var valid = userReservations.Where(r => r.Status != ReservationStatuses.Cancelled).ToList();

                item.ReservationCount = valid.Count;
                item.CancelledCount = userReservations.Count - valid.Count;
                item.TotalSpend = valid.Where(r => r.PaymentStatus == PaymentStatuses.Paid).Sum(r => r.TotalPrice);
                item.LastStayDate = valid.Where(r => r.CheckOutDate.Date <= today).Select(r => (DateTime?)r.CheckOutDate).Max();
                item.NextStayDate = valid.Where(r => r.CheckInDate.Date >= today).Select(r => (DateTime?)r.CheckInDate).Min();
                item.Segment = CustomerSegments.Decide(item.TotalSpend, item.CreatedDate, today);
            }

            return values;
        }

        public async Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id)
        {
            if (!IsValidId(id)) return null;

            var value = await _appUserCollection.Find(x => x.AppUserId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdAppUserDto>(value);
        }

        public async Task<bool> EmailExistsAsync(string email, string? exceptAppUserId = null)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            var normalized = email.Trim().ToLowerInvariant();

            var users = await _appUserCollection.Find(x => x.Email != null).ToListAsync();
            return users.Any(x => x.Email.Trim().ToLowerInvariant() == normalized && x.AppUserId != exceptAppUserId);
        }

        public async Task CreateAppUserAsync(CreateAppUserDto createAppUserDto)
        {
            var value = _mapper.Map<AppUser>(createAppUserDto);
            value.Email = value.Email.Trim();
            await _appUserCollection.InsertOneAsync(value);
        }

        public async Task<bool> UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto)
        {
            if (!IsValidId(updateAppUserDto.AppUserId)) return false;

            var existing = await _appUserCollection.Find(x => x.AppUserId == updateAppUserDto.AppUserId).FirstOrDefaultAsync();
            if (existing == null) return false;

            var value = _mapper.Map<AppUser>(updateAppUserDto);
            value.Email = value.Email.Trim();
            value.CreatedDate = existing.CreatedDate;     

            await _appUserCollection.ReplaceOneAsync(x => x.AppUserId == updateAppUserDto.AppUserId, value);
            return true;
        }

        public async Task<bool> DeleteAppUserAsync(string id)
        {
            if (!IsValidId(id)) return false;
            var hasReservations = await _reservationCollection.Find(x => x.AppUserId == id).AnyAsync();
            var hasReviews = await _reviewCollection.Find(x => x.AppUserId == id).AnyAsync();
            if (hasReservations || hasReviews) return false;

            var result = await _appUserCollection.DeleteOneAsync(x => x.AppUserId == id);
            return result.DeletedCount > 0;
        }

        public async Task ToggleActiveAsync(string id)
        {
            if (!IsValidId(id)) return;

            var value = await _appUserCollection.Find(x => x.AppUserId == id).FirstOrDefaultAsync();
            if (value == null) return;

            var update = Builders<AppUser>.Update.Set(x => x.IsActive, !value.IsActive);
            await _appUserCollection.UpdateOneAsync(x => x.AppUserId == id, update);
        }
    }
}