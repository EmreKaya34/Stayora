namespace MYAcademy_AirbnbProject.Dtos.DistrictDtos
{
    public class ResultDistrictWithStatsDto
    {
        public string DistrictId { get; set; }
        public string DistrictName { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool IsShowcase { get; set; }
        public bool IsActive { get; set; }
        public int HouseCount { get; set; }         
        public decimal AveragePrice { get; set; }   
        public int ReservationCount { get; set; }   
        public decimal Revenue { get; set; }         
        public double AverageRating { get; set; }  
        public int ReviewCount { get; set; }
    }
}