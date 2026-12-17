namespace MYAcademy_AirbnbProject.Dtos.ReviewDtos
{
    public class ResultReviewWithDetailsDto
    {
        public string ReviewId { get; set; }
        public string Comment { get; set; }
        public int Rating { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Status { get; set; }          
        public string HouseId { get; set; }
        public string HouseTitle { get; set; }      
        public string? HouseImageUrl { get; set; }
        public string DistrictName { get; set; }
        public string AppUserId { get; set; }
        public string CustomerName { get; set; } 
        public string? CustomerCountry { get; set; }
        public string? CustomerImageUrl { get; set; }
    }
}