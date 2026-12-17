namespace MYAcademy_AirbnbProject.Dtos.PublicDtos
{
    public class PublicStayDetailDto
    {
        public PublicStayDto Stay { get; set; }
        public string? CategoryDescription { get; set; }
        public string? DistrictDescription { get; set; }
        public List<PublicAmenityDto> Amenities { get; set; } = new();
        public List<PublicReviewDto> Reviews { get; set; } = new();
        public List<PublicStayDto> Similar { get; set; } = new();
        public List<PublicBookedRangeDto> BookedRanges { get; set; } = new();
    }
}
