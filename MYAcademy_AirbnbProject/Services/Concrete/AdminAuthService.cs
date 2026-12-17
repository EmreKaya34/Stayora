using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.AdminDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class AdminAuthService : IAdminAuthService
    {
        private const int MaxFailedAttempts = 5;
        private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(5);

        private readonly IMongoCollection<Admin> _adminCollection;
        private readonly IMemoryCache _cache;
        private readonly PasswordHasher<Admin> _passwordHasher = new();
        private readonly IStringLocalizer<SharedResource> _localizer;

        public AdminAuthService(IMongoDatabase database, IOptions<MongoDbSettings> mongoDbSettings, IMemoryCache cache, IStringLocalizer<SharedResource> localizer)
        {
            _adminCollection = database.GetCollection<Admin>(mongoDbSettings.Value.AdminCollectionName);
            _cache = cache;
            _localizer = localizer;
        }

        private static string FailKey(string username) => $"admin-login-fail:{username}";
        private static string LockKey(string username) => $"admin-login-lock:{username}";

        public async Task<(ResultAdminDto? Admin, string? Error)> LoginAsync(string username, string password)
        {
            var name = (username ?? "").Trim().ToLowerInvariant();
            if (name.Length == 0 || string.IsNullOrEmpty(password))
                return (null, _localizer["Kullanıcı adı veya şifre hatalı."]);

            if (_cache.TryGetValue(LockKey(name), out DateTime lockedUntil) && lockedUntil > DateTime.UtcNow)
            {
                var minutes = Math.Max(1, (int)Math.Ceiling((lockedUntil - DateTime.UtcNow).TotalMinutes));
                return (null, _localizer["Çok fazla hatalı deneme yapıldı. {0} dakika sonra tekrar deneyin.", minutes]);
            }

            var admin = await _adminCollection.Find(x => x.Username == name).FirstOrDefaultAsync();
            var result = admin == null
                ? PasswordVerificationResult.Failed
                : _passwordHasher.VerifyHashedPassword(admin, admin.PasswordHash ?? "", password);

            if (admin == null || result == PasswordVerificationResult.Failed)
            {
                var failures = _cache.GetOrCreate(FailKey(name), e => { e.AbsoluteExpirationRelativeToNow = LockoutDuration; return 0; }) + 1;
                _cache.Set(FailKey(name), failures, LockoutDuration);
                if (failures >= MaxFailedAttempts)
                {
                    _cache.Set(LockKey(name), DateTime.UtcNow.Add(LockoutDuration), LockoutDuration);
                    _cache.Remove(FailKey(name));
                    return (null, _localizer["Çok fazla hatalı deneme yapıldı. {0} dakika sonra tekrar deneyin.", LockoutDuration.TotalMinutes]);
                }
                return (null, _localizer["Kullanıcı adı veya şifre hatalı."]);
            }

            _cache.Remove(FailKey(name));

            var update = Builders<Admin>.Update.Set(x => x.LastLoginDate, DateTime.UtcNow);
            if (result == PasswordVerificationResult.SuccessRehashNeeded)
                update = update.Set(x => x.PasswordHash, _passwordHasher.HashPassword(admin, password));
            await _adminCollection.UpdateOneAsync(x => x.AdminId == admin.AdminId, update);

            return (new ResultAdminDto
            {
                AdminId = admin.AdminId,
                FullName = admin.FullName,
                Username = admin.Username,
                Email = admin.Email,
                LastLoginDate = admin.LastLoginDate
            }, null);
        }
    }
}
