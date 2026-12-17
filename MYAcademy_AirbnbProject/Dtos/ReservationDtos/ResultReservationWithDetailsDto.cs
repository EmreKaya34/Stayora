namespace MYAcademy_AirbnbProject.Dtos.ReservationDtos
{
    public class ResultReservationWithDetailsDto
    {
        public string ReservationId { get; set; }
        public string HouseId { get; set; }
        public string HouseTitle { get; set; }
        public string HouseImageUrl { get; set; }
        public string DistrictName { get; set; }
        public string AppUserId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerCountry { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int GuestCount { get; set; }
        public decimal PricePerNight { get; set; }
        public int NightCount { get; set; }
        public decimal TotalPrice { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public string Status { get; set; }
        public string? Note { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? CancelledDate { get; set; }
    }
}