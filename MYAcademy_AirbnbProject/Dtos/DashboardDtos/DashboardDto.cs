namespace MYAcademy_AirbnbProject.Dtos.DashboardDtos
{
    public class DashboardDto
    {
        public DateTime Today { get; set; }

        public decimal TotalRevenue { get; set; }
        public decimal MonthRevenue { get; set; }
        public decimal PreviousMonthRevenue { get; set; }
        public decimal ExpectedRevenue { get; set; }

        public int TotalReservations { get; set; }
        public int ActiveReservations { get; set; }
        public int PendingReservations { get; set; }
        public int CancelledReservations { get; set; }
        public int CancelRate { get; set; }
        public double AverageStay { get; set; }
        public decimal AverageBasket { get; set; }
        public int UpcomingCheckInCount { get; set; }

        public int MonthOccupancy { get; set; }
        public int MonthBookedNights { get; set; }
        public int MonthCapacityNights { get; set; }

        public int HouseCount { get; set; }
        public int PublishedHouseCount { get; set; }
        public decimal AverageNightlyPrice { get; set; }

        public int CustomerCount { get; set; }
        public int ActiveCustomerCount { get; set; }
        public int VipCustomerCount { get; set; }
        public int NewCustomerCount { get; set; }

        public double AverageRating { get; set; }
        public int ApprovedReviewCount { get; set; }
        public int PendingReviewCount { get; set; }
        public int PositiveRate { get; set; }

        public List<DashboardMonthDto> Months { get; set; } = new();
        public List<DashboardDistrictDto> Districts { get; set; } = new();
        public int[] RatingDistribution { get; set; } = new int[5];
        public List<DashboardHouseDto> TopHouses { get; set; } = new();
        public List<DashboardUpcomingDto> Upcoming { get; set; } = new();
    }

    public class DashboardMonthDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal PaidRevenue { get; set; }
        public decimal ExpectedRevenue { get; set; }
        public int Reservations { get; set; }
        public int BookedNights { get; set; }
        public int CapacityNights { get; set; }
        public int Occupancy { get; set; }
        public bool IsCurrent { get; set; }
        public bool IsFuture { get; set; }
    }

    public class DashboardDistrictDto
    {
        public string DistrictName { get; set; }
        public int HouseCount { get; set; }
        public int Reservations { get; set; }
        public decimal Revenue { get; set; }
        public decimal AveragePrice { get; set; }
    }

    public class DashboardHouseDto
    {
        public string HouseId { get; set; }
        public string Title { get; set; }
        public string DistrictName { get; set; }
        public int Reservations { get; set; }
        public decimal Revenue { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
    }

    public class DashboardUpcomingDto
    {
        public string ReservationId { get; set; }
        public string CustomerName { get; set; }
        public string HouseTitle { get; set; }
        public DateTime CheckInDate { get; set; }
        public int NightCount { get; set; }
        public int GuestCount { get; set; }
        public string Status { get; set; }
    }
}
