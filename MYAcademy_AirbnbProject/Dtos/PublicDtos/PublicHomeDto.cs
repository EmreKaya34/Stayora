namespace MYAcademy_AirbnbProject.Dtos.PublicDtos
{
    public class PublicHomeDto
    {
        public List<PublicStayDto> Stays { get; set; } = new();
        public List<PublicDistrictDto> Districts { get; set; } = new();
        public List<PublicCategoryDto> Categories { get; set; } = new();
        public List<PublicReviewDto> Reviews { get; set; } = new();
    }
}
