namespace MYAcademy_AirbnbProject.Dtos.PublicDtos
{
    public class PublicDistrictDto
    {
        public string DistrictId { get; set; }
        public string DistrictName { get; set; }
        public string Description { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsShowcase { get; set; }
        public int StayCount { get; set; }
        public decimal AveragePrice { get; set; }
    }
}
