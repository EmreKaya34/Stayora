using AutoMapper;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Helpers;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class ReservationService : IReservationService
    {
        private const int MaxNights = 30;

        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public ReservationService(IMongoDatabase database, IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper, IStringLocalizer<SharedResource> localizer)
        {
            var settings = mongoDbSettings.Value;
            _reservationCollection = database.GetCollection<Reservation>(settings.ReservationCollectionName);
            _houseCollection = database.GetCollection<House>(settings.HouseCollectionName);
            _appUserCollection = database.GetCollection<AppUser>(settings.AppUserCollectionName);
            _districtCollection = database.GetCollection<District>(settings.DistrictCollectionName);
            _mapper = mapper;
            _localizer = localizer;
        }

        private static bool IsValidId(string? id) => ObjectId.TryParse(id, out _);

        private static DateTime AsDate(DateTime d) => DateTime.SpecifyKind(d.Date, DateTimeKind.Utc);
        private static DateTime Today => AsDate(DateTime.Today);

        public async Task<List<ResultReservationWithDetailsDto>> GetAllReservationsWithDetailsAsync()
        {
            var reservations = await _reservationCollection.Find(x => true).SortByDescending(x => x.CheckInDate).ToListAsync();
            var houses = (await _houseCollection.Find(x => true).ToListAsync()).Localize().ToDictionary(x => x.HouseId);
            var users = (await _appUserCollection.Find(x => true).ToListAsync()).ToDictionary(x => x.AppUserId);
            var districts = (await _districtCollection.Find(x => true).ToListAsync()).Localize().ToDictionary(x => x.DistrictId);

            return reservations.Select(r =>
            {
                houses.TryGetValue(r.HouseId ?? "", out var house);
                users.TryGetValue(r.AppUserId ?? "", out var user);
                District? district = null;
                if (house != null) districts.TryGetValue(house.DistrictId ?? "", out district);
                var dto = _mapper.Map<ResultReservationWithDetailsDto>(r);

                dto.HouseTitle = house?.Title ?? _localizer["Silinmiş konaklama"].Value;
                dto.HouseImageUrl = house?.ImageUrl;
                dto.DistrictName = district?.DistrictName ?? "—";
                dto.CustomerName = user != null ? $"{user.FirstName} {user.LastName}" : _localizer["Silinmiş müşteri"].Value;
                dto.CustomerEmail = user?.Email ?? "—";
                dto.CustomerCountry = user?.Country;
                return dto;
            }).ToList();
        }

        public async Task<GetByIdReservationDto?> GetByIdReservationAsync(string id)
        {
            if (!IsValidId(id)) return null;
            var value = await _reservationCollection.Find(x => x.ReservationId == id).FirstOrDefaultAsync();
            return value == null ? null : _mapper.Map<GetByIdReservationDto>(value);
        }

        public async Task<Dictionary<string, string>> ValidateReservationAsync(CreateReservationDto dto, string? excludeReservationId = null)
            => (await ValidateCoreAsync(dto, excludeReservationId)).Errors;

        private async Task<(Dictionary<string, string> Errors, House? House)> ValidateCoreAsync(CreateReservationDto dto, string? excludeId)
        {
            var errors = new Dictionary<string, string>();
            var isNew = excludeId == null;
            House? house = null;
            if (IsValidId(dto.HouseId))
                house = await _houseCollection.Find(x => x.HouseId == dto.HouseId).FirstOrDefaultAsync();
            if (house == null)
                errors[nameof(dto.HouseId)] = _localizer["Seçilen konaklama bulunamadı."];

            AppUser? user = null;
            if (IsValidId(dto.AppUserId))
                user = await _appUserCollection.Find(x => x.AppUserId == dto.AppUserId).FirstOrDefaultAsync();
            if (user == null)
                errors[nameof(dto.AppUserId)] = _localizer["Seçilen müşteri bulunamadı."];
            else if (isNew && !user.IsActive)
                errors[nameof(dto.AppUserId)] = _localizer["Pasif müşteri için yeni rezervasyon oluşturulamaz."];
            if (!ReservationStatuses.All.Contains(dto.Status))
                errors[nameof(dto.Status)] = _localizer["Geçersiz rezervasyon durumu."];
            if (!PaymentStatuses.All.Contains(dto.PaymentStatus))
                errors[nameof(dto.PaymentStatus)] = _localizer["Geçersiz ödeme durumu."];
            if (!PaymentMethods.All.Contains(dto.PaymentMethod))
                errors[nameof(dto.PaymentMethod)] = _localizer["Geçersiz ödeme yöntemi."];

            if (dto.CheckInDate == null || dto.CheckOutDate == null)
                return (errors, house);

            var checkIn = AsDate(dto.CheckInDate.Value);
            var checkOut = AsDate(dto.CheckOutDate.Value);
            var nights = (checkOut - checkIn).Days;

            if (nights <= 0)
                errors[nameof(dto.CheckOutDate)] = _localizer["Çıkış tarihi giriş tarihinden sonra olmalıdır."];
            else if (nights > MaxNights)
                errors[nameof(dto.CheckOutDate)] = _localizer["Bir rezervasyon en fazla {0} gece olabilir.", MaxNights];

            if (isNew && checkIn < Today)
                errors[nameof(dto.CheckInDate)] = _localizer["Giriş tarihi bugünden önce olamaz."];

            if (dto.Status == ReservationStatuses.Completed && checkOut > Today)
                errors[nameof(dto.Status)] = _localizer["Çıkış tarihi gelmeden rezervasyon \"Tamamlandı\" yapılamaz."];

            if (house == null) return (errors, house);

   
            if (dto.GuestCount > house.GuestCapacity)
                errors[nameof(dto.GuestCount)] = _localizer["Bu konaklama en fazla {0} kişiliktir.", house.GuestCapacity];

            if (nights > 0 && ReservationStatuses.BlocksDates(dto.Status))
            {
                var conflict = await FindConflictAsync(house.HouseId, checkIn, checkOut, excludeId);
                if (conflict != null)
                    errors[nameof(dto.CheckInDate)] =
                        _localizer["Bu tarihlerde konaklama dolu: {0:dd.MM.yyyy} – {1:dd.MM.yyyy} arasında başka bir rezervasyon var.", conflict.CheckInDate, conflict.CheckOutDate];
            }

            return (errors, house);
        }

        private async Task<Reservation?> FindConflictAsync(string houseId, DateTime checkIn, DateTime checkOut, string? excludeId)
        {
            var filter = Builders<Reservation>.Filter.Eq(x => x.HouseId, houseId)
                       & Builders<Reservation>.Filter.Ne(x => x.Status, ReservationStatuses.Cancelled)
                       & Builders<Reservation>.Filter.Lt(x => x.CheckInDate, checkOut)
                       & Builders<Reservation>.Filter.Gt(x => x.CheckOutDate, checkIn);
            if (IsValidId(excludeId))
                filter &= Builders<Reservation>.Filter.Ne(x => x.ReservationId, excludeId);

            return await _reservationCollection.Find(filter).SortBy(x => x.CheckInDate).FirstOrDefaultAsync();
        }

        public async Task<Dictionary<string, string>> CreateReservationAsync(CreateReservationDto dto)
        {
            var (errors, house) = await ValidateCoreAsync(dto, null);
            if (errors.Any() || house == null) return errors;

            var checkIn = AsDate(dto.CheckInDate!.Value);
            var checkOut = AsDate(dto.CheckOutDate!.Value);
            var nights = (checkOut - checkIn).Days;

            var reservation = new Reservation
            {
                HouseId = dto.HouseId,
                AppUserId = dto.AppUserId,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                GuestCount = dto.GuestCount,
                PricePerNight = house.PricePerNight,        
                NightCount = nights,
                TotalPrice = house.PricePerNight * nights,
                PaymentMethod = dto.PaymentMethod,
                PaymentStatus = dto.PaymentStatus,
                Status = dto.Status,
                Note = dto.Note?.Trim() ?? "",
                CreatedDate = DateTime.UtcNow,
                CancelledDate = dto.Status == ReservationStatuses.Cancelled ? DateTime.UtcNow : null
            };

            await _reservationCollection.InsertOneAsync(reservation);
            return errors;
        }

        public async Task<Dictionary<string, string>> UpdateReservationAsync(UpdateReservationDto dto)
        {
            var existing = IsValidId(dto.ReservationId)
                ? await _reservationCollection.Find(x => x.ReservationId == dto.ReservationId).FirstOrDefaultAsync()
                : null;
            if (existing == null)
                return new Dictionary<string, string> { [""] = _localizer["Rezervasyon bulunamadı."].Value };

            var (errors, house) = await ValidateCoreAsync(dto, existing.ReservationId);
            if (errors.Any() || house == null) return errors;

            var checkIn = AsDate(dto.CheckInDate!.Value);
            var checkOut = AsDate(dto.CheckOutDate!.Value);
            var nights = (checkOut - checkIn).Days;
            var pricePerNight = existing.HouseId == dto.HouseId ? existing.PricePerNight : house.PricePerNight;

            existing.HouseId = dto.HouseId;
            existing.AppUserId = dto.AppUserId;
            existing.CheckInDate = checkIn;
            existing.CheckOutDate = checkOut;
            existing.GuestCount = dto.GuestCount;
            existing.PricePerNight = pricePerNight;
            existing.NightCount = nights;
            existing.TotalPrice = pricePerNight * nights;
            existing.PaymentMethod = dto.PaymentMethod;
            existing.PaymentStatus = dto.PaymentStatus;
            existing.Note = dto.Note?.Trim() ?? "";


            await _reservationCollection.ReplaceOneAsync(x => x.ReservationId == existing.ReservationId, existing);
            return errors;
        }

        public Task<string?> SetStatusAsync(string id, string status) => UpdateStatusAsync(id, status, null);

        public async Task<string?> UpdateStatusAsync(string id, string status, string? paymentStatus)
        {
            if (!ReservationStatuses.All.Contains(status)) return _localizer["Geçersiz rezervasyon durumu."].Value;
            if (paymentStatus != null && !PaymentStatuses.All.Contains(paymentStatus)) return _localizer["Geçersiz ödeme durumu."].Value;

            var existing = IsValidId(id) ? await _reservationCollection.Find(x => x.ReservationId == id).FirstOrDefaultAsync() : null;
            if (existing == null) return _localizer["Rezervasyon bulunamadı."].Value;
            if (existing.Status == status && (paymentStatus == null || existing.PaymentStatus == paymentStatus)) return null;

            if (status == ReservationStatuses.Completed && existing.Status != ReservationStatuses.Completed && existing.CheckOutDate > Today)
                return _localizer["Çıkış tarihi gelmeden rezervasyon \"Tamamlandı\" yapılamaz."].Value;

            if (existing.Status == ReservationStatuses.Cancelled && status != ReservationStatuses.Cancelled)
            {
                var conflict = await FindConflictAsync(existing.HouseId, existing.CheckInDate, existing.CheckOutDate, existing.ReservationId);
                if (conflict != null)
                    return _localizer["Bu tarihler artık dolu ({0:dd.MM.yyyy} – {1:dd.MM.yyyy}); rezervasyon yeniden açılamaz.", conflict.CheckInDate, conflict.CheckOutDate].Value;
            }

            if (paymentStatus != null) existing.PaymentStatus = paymentStatus;
            ApplyStatus(existing, status);
            await _reservationCollection.ReplaceOneAsync(x => x.ReservationId == existing.ReservationId, existing);
            return null;
        }

        public async Task<bool> SetNoteAsync(string id, string? note)
        {
            if (!IsValidId(id)) return false;
            var text = (note ?? "").Trim();
            if (text.Length > 500) text = text[..500];
            var update = Builders<Reservation>.Update.Set(x => x.Note, text);
            var result = await _reservationCollection.UpdateOneAsync(x => x.ReservationId == id, update);
            return result.MatchedCount > 0;
        }

        public async Task<Dictionary<string, int>> GetStatusCountsAsync()
        {
            var groups = await _reservationCollection.Aggregate()
                .Group(x => x.Status, g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();
            var counts = ReservationStatuses.All.ToDictionary(s => s, s => 0);
            foreach (var g in groups.Where(g => g.Status != null))
                counts[g.Status] = g.Count;
            return counts;
        }

        private static void ApplyStatus(Reservation reservation, string status)
        {
            if (status == ReservationStatuses.Cancelled)
            {
                if (reservation.Status != ReservationStatuses.Cancelled)
                    reservation.CancelledDate = DateTime.UtcNow;
                if (reservation.PaymentStatus == PaymentStatuses.Paid)
                    reservation.PaymentStatus = PaymentStatuses.Refunded;   
            }
            else
            {
                reservation.CancelledDate = null;
            }
            reservation.Status = status;
        }

        public async Task<int> CloseExpiredReservationsAsync()
        {
            var today = Today;
            var expired = await _reservationCollection.Find(x =>
                (x.Status == ReservationStatuses.Confirmed && x.CheckOutDate < today) ||
                (x.Status == ReservationStatuses.Pending && x.CheckInDate < today)).ToListAsync();

            foreach (var reservation in expired)
            {
                var previous = reservation.Status;
                ApplyStatus(reservation, previous == ReservationStatuses.Confirmed ? ReservationStatuses.Completed : ReservationStatuses.Cancelled);
                var update = Builders<Reservation>.Update
                    .Set(x => x.Status, reservation.Status)
                    .Set(x => x.PaymentStatus, reservation.PaymentStatus)
                    .Set(x => x.CancelledDate, reservation.CancelledDate);
                await _reservationCollection.UpdateOneAsync(x => x.ReservationId == reservation.ReservationId && x.Status == previous, update);
            }
            return expired.Count;
        }

        public async Task<bool> DeleteReservationAsync(string id)
        {
            if (!IsValidId(id)) return false;
            var result = await _reservationCollection.DeleteOneAsync(x => x.ReservationId == id);
            return result.DeletedCount > 0;
        }
    }
}