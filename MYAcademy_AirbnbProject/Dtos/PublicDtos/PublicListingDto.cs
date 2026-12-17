namespace MYAcademy_AirbnbProject.Dtos.PublicDtos
{
    public class PublicListingDto
    {
        public List<PublicStayDto> Stays { get; set; } = new();
        public List<string> DistrictNames { get; set; } = new();
        public List<string> CategoryNames { get; set; } = new();
        public List<string> AmenityNames { get; set; } = new();
        public List<PublicBookedRangeDto> BookedRanges { get; set; } = new();
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
    }
}
