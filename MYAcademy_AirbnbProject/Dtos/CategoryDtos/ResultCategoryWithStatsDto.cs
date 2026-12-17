namespace MYAcademy_AirbnbProject.Dtos.CategoryDtos
{
    public class ResultCategoryWithStatsDto
    {
        public string CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string? Description { get; set; }
        public string Icon { get; set; }
        public bool IsActive { get; set; }
        public bool IsShowcase { get; set; }
        public int HouseCount { get; set; }          
        public decimal AveragePrice { get; set; }   
    }
}