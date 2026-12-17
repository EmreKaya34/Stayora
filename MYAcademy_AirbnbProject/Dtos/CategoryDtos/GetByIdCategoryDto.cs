namespace MYAcademy_AirbnbProject.Dtos.CategoryDtos
{
    public class GetByIdCategoryDto
    {
        public string CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string? Description { get; set; }
        public string? CategoryNameEn { get; set; }

        public string? CategoryNameIt { get; set; }

        public string? DescriptionEn { get; set; }

        public string? DescriptionIt { get; set; }

        public string Icon { get; set; }
        public bool IsActive { get; set; }
        public bool IsShowcase { get; set; }
    }
}
