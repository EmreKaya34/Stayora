namespace MYAcademy_AirbnbProject.Dtos.ReservationDtos
{

    public class UpdateReservationDto : CreateReservationDto
    {
        public string ReservationId { get; set; }
        public decimal PricePerNight { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}