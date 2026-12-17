namespace MYAcademy_AirbnbProject.Dtos.AmenityDtos
{
    public class GetByIdAmenityDto
    {
        public string AmenityId { get; set; }
        public string AmenityName { get; set; }
        public string? AmenityNameEn { get; set; }

        public string? AmenityNameIt { get; set; }

        public string Icon { get; set; }
        public bool IsActive { get; set; }
    }
}
