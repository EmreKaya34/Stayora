using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.DashboardDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Helpers;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class DashboardService : IDashboardService
    {
        private const int PastMonths = 5;
        private const int FutureMonths = 2;

        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public DashboardService(IMongoDatabase database, IOptions<MongoDbSettings> mongoDbSettings, IStringLocalizer<SharedResource> localizer)
        {
            var settings = mongoDbSettings.Value;
            _reservationCollection = database.GetCollection<Reservation>(settings.ReservationCollectionName);
            _houseCollection = database.GetCollection<House>(settings.HouseCollectionName);
            _districtCollection = database.GetCollection<District>(settings.DistrictCollectionName);
            _appUserCollection = database.GetCollection<AppUser>(settings.AppUserCollectionName);
            _reviewCollection = database.GetCollection<Review>(settings.ReviewCollectionName);
            _localizer = localizer;
        }

        private static DateTime AsDate(DateTime d) => DateTime.SpecifyKind(d.Date, DateTimeKind.Utc);
        private static DateTime MonthStart(DateTime d) => new DateTime(d.Year, d.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        private static bool IsRevenue(Reservation r) => r.Status != ReservationStatuses.Cancelled && r.PaymentStatus == PaymentStatuses.Paid;
        private static bool IsExpected(Reservation r) => r.Status != ReservationStatuses.Cancelled && r.PaymentStatus == PaymentStatuses.Unpaid;

        private static int OverlapNights(Reservation r, DateTime from, DateTime to)
        {
            var start = r.CheckInDate > from ? r.CheckInDate : from;
            var end = r.CheckOutDate < to ? r.CheckOutDate : to;
            return Math.Max(0, (end - start).Days);
        }

        public async Task<DashboardDto> GetDashboardAsync()
        {
            var today = AsDate(DateTime.Today);
            var thisMonth = MonthStart(today);
            var nextMonth = thisMonth.AddMonths(1);
            var windowStart = thisMonth.AddMonths(-PastMonths);
            var windowEnd = thisMonth.AddMonths(FutureMonths + 1);

            var reservations = await _reservationCollection.Find(x => true).ToListAsync();
            var houses = (await _houseCollection.Find(x => true).ToListAsync()).Localize();
            var districts = (await _districtCollection.Find(x => true).ToListAsync()).Localize().ToDictionary(x => x.DistrictId);
            var users = await _appUserCollection.Find(x => true).ToListAsync();
            var approvedReviews = await _reviewCollection.Find(x => x.Status == ReviewStatuses.Approved).ToListAsync();

            var active = reservations.Where(r => ReservationStatuses.BlocksDates(r.Status)).ToList();
            var paid = reservations.Where(IsRevenue).ToList();
            var houseIndex = houses.ToDictionary(x => x.HouseId);
            string DistrictOf(string? houseId) =>
                houseId != null && houseIndex.TryGetValue(houseId, out var h) && districts.TryGetValue(h.DistrictId ?? "", out var d)
                    ? d.DistrictName : _localizer["Bilinmeyen bölge"].Value;

            var dto = new DashboardDto { Today = today };

            dto.TotalRevenue = paid.Sum(x => x.TotalPrice);
            dto.ExpectedRevenue = reservations.Where(IsExpected).Sum(x => x.TotalPrice);
            dto.MonthRevenue = paid.Where(x => x.CheckInDate >= thisMonth && x.CheckInDate < nextMonth).Sum(x => x.TotalPrice);
            dto.PreviousMonthRevenue = paid.Where(x => x.CheckInDate >= thisMonth.AddMonths(-1) && x.CheckInDate < thisMonth).Sum(x => x.TotalPrice);

            dto.TotalReservations = reservations.Count;
            dto.ActiveReservations = reservations.Count(x => x.Status == ReservationStatuses.Pending || x.Status == ReservationStatuses.Confirmed);
            dto.PendingReservations = reservations.Count(x => x.Status == ReservationStatuses.Pending);
            dto.CancelledReservations = reservations.Count(x => x.Status == ReservationStatuses.Cancelled);
            dto.CancelRate = reservations.Count > 0 ? (int)Math.Round(100.0 * dto.CancelledReservations / reservations.Count) : 0;
            dto.AverageStay = active.Any() ? Math.Round(active.Average(x => x.NightCount), 1) : 0;
            dto.AverageBasket = active.Any() ? Math.Round(active.Average(x => x.TotalPrice), 0) : 0;

            var daysInMonth = DateTime.DaysInMonth(today.Year, today.Month);
            dto.MonthBookedNights = active.Sum(r => OverlapNights(r, thisMonth, nextMonth));
            dto.MonthCapacityNights = houses.Count * daysInMonth;
            dto.MonthOccupancy = dto.MonthCapacityNights > 0 ? (int)Math.Round(100.0 * dto.MonthBookedNights / dto.MonthCapacityNights) : 0;

            dto.HouseCount = houses.Count;
            dto.PublishedHouseCount = houses.Count(x => x.IsPublished);
            dto.AverageNightlyPrice = houses.Any() ? Math.Round(houses.Average(x => x.PricePerNight), 0) : 0;

            var spendByUser = paid.GroupBy(x => x.AppUserId ?? "").ToDictionary(g => g.Key, g => g.Sum(x => x.TotalPrice));
            dto.CustomerCount = users.Count;
            dto.ActiveCustomerCount = users.Count(x => x.IsActive);
            dto.VipCustomerCount = users.Count(u => CustomerSegments.Decide(spendByUser.GetValueOrDefault(u.AppUserId ?? ""), u.CreatedDate, today) == CustomerSegments.Vip);
            dto.NewCustomerCount = users.Count(u => (today - AsDate(u.CreatedDate)).TotalDays <= CustomerSegments.NewCustomerDays);

            dto.ApprovedReviewCount = approvedReviews.Count;
            dto.AverageRating = approvedReviews.Any() ? Math.Round(approvedReviews.Average(x => x.Rating), 1) : 0;
            dto.PositiveRate = approvedReviews.Any() ? (int)Math.Round(100.0 * approvedReviews.Count(x => x.Rating >= 4) / approvedReviews.Count) : 0;
            dto.PendingReviewCount = (int)await _reviewCollection.CountDocumentsAsync(x => x.Status == ReviewStatuses.Pending);

            var ratingGroups = await _reviewCollection.Aggregate()
                .Match(x => x.Status == ReviewStatuses.Approved)
                .Group(x => x.Rating, g => new { Rating = g.Key, Count = g.Count() })
                .ToListAsync();
            foreach (var g in ratingGroups.Where(g => g.Rating >= 1 && g.Rating <= 5))
                dto.RatingDistribution[g.Rating - 1] = g.Count;

            var monthlyGroups = await _reservationCollection.Aggregate()
                .Match(x => x.Status != ReservationStatuses.Cancelled && x.CheckInDate >= windowStart && x.CheckInDate < windowEnd)
                .Group(x => new { x.CheckInDate.Year, x.CheckInDate.Month, x.PaymentStatus },
                       g => new { g.Key.Year, g.Key.Month, g.Key.PaymentStatus, Total = g.Sum(x => x.TotalPrice), Count = g.Count() })
                .ToListAsync();

            for (var m = windowStart; m < windowEnd; m = m.AddMonths(1))
            {
                var groups = monthlyGroups.Where(g => g.Year == m.Year && g.Month == m.Month).ToList();
                var capacity = houses.Count * DateTime.DaysInMonth(m.Year, m.Month);
                var booked = active.Sum(r => OverlapNights(r, m, m.AddMonths(1)));
                dto.Months.Add(new DashboardMonthDto
                {
                    Year = m.Year,
                    Month = m.Month,
                    PaidRevenue = groups.Where(g => g.PaymentStatus == PaymentStatuses.Paid).Sum(g => g.Total),
                    ExpectedRevenue = groups.Where(g => g.PaymentStatus == PaymentStatuses.Unpaid).Sum(g => g.Total),
                    Reservations = groups.Sum(g => g.Count),
                    BookedNights = booked,
                    CapacityNights = capacity,
                    Occupancy = capacity > 0 ? (int)Math.Round(100.0 * booked / capacity) : 0,
                    IsCurrent = m == thisMonth,
                    IsFuture = m > thisMonth
                });
            }

            dto.Districts = districts.Values.Select(d =>
            {
                var districtHouses = houses.Where(h => h.DistrictId == d.DistrictId).ToList();
                var ids = districtHouses.Select(h => h.HouseId).ToHashSet();
                return new DashboardDistrictDto
                {
                    DistrictName = d.DistrictName,
                    HouseCount = districtHouses.Count,
                    Reservations = active.Count(r => ids.Contains(r.HouseId)),
                    Revenue = paid.Where(r => ids.Contains(r.HouseId)).Sum(r => r.TotalPrice),
                    AveragePrice = districtHouses.Any() ? Math.Round(districtHouses.Average(h => h.PricePerNight), 0) : 0
                };
            }).OrderByDescending(x => x.Revenue).ToList();

            dto.TopHouses = houses.Select(h =>
            {
                var ratings = approvedReviews.Where(r => r.HouseId == h.HouseId).Select(r => r.Rating).ToList();
                return new DashboardHouseDto
                {
                    HouseId = h.HouseId,
                    Title = h.Title,
                    DistrictName = DistrictOf(h.HouseId),
                    Reservations = active.Count(r => r.HouseId == h.HouseId),
                    Revenue = paid.Where(r => r.HouseId == h.HouseId).Sum(r => r.TotalPrice),
                    AverageRating = ratings.Any() ? Math.Round(ratings.Average(), 1) : 0,
                    ReviewCount = ratings.Count
                };
            }).OrderByDescending(x => x.Revenue).Take(5).ToList();

            var userIndex = users.ToDictionary(x => x.AppUserId);
            var upcoming = active
                .Where(r => r.CheckInDate >= today && r.CheckInDate <= today.AddDays(7))
                .OrderBy(r => r.CheckInDate)
                .ToList();
            dto.UpcomingCheckInCount = upcoming.Count;
            dto.Upcoming = upcoming.Take(6).Select(r => new DashboardUpcomingDto
            {
                ReservationId = r.ReservationId,
                CustomerName = r.AppUserId != null && userIndex.TryGetValue(r.AppUserId, out var u) ? $"{u.FirstName} {u.LastName}" : _localizer["Silinmiş müşteri"].Value,
                HouseTitle = r.HouseId != null && houseIndex.TryGetValue(r.HouseId, out var h) ? h.Title : _localizer["Silinmiş konaklama"].Value,
                CheckInDate = r.CheckInDate,
                NightCount = r.NightCount,
                GuestCount = r.GuestCount,
                Status = r.Status
            }).ToList();

            return dto;
        }
    }
}
