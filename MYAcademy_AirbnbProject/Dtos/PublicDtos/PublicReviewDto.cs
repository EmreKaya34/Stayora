namespace MYAcademy_AirbnbProject.Dtos.PublicDtos
{
    public class PublicReviewDto
    {
        public string ReviewId { get; set; }
        public string HouseId { get; set; }
        public string HouseTitle { get; set; }
        public string DistrictName { get; set; }
        public string CustomerName { get; set; }
        public string? CustomerCountry { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
