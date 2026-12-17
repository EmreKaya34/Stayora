namespace MYAcademy_AirbnbProject.Dtos.AmenityDtos
{
    public class ResultAmenityWithUsageDto
    {
        public string AmenityId { get; set; }
        public string AmenityName { get; set; }
        public string Icon { get; set; }
        public bool IsActive { get; set; }
        public int HouseCount { get; set; }   
        public int UsagePercent { get; set; }    
    }
}