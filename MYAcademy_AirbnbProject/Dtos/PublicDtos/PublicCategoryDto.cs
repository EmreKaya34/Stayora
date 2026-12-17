namespace MYAcademy_AirbnbProject.Dtos.PublicDtos
{
    public class PublicCategoryDto
    {
        public string CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public string? Icon { get; set; }
        public bool IsShowcase { get; set; }
        public int StayCount { get; set; }
        public string? ImageUrl { get; set; }
    }
}
