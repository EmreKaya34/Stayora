namespace MYAcademy_AirbnbProject.Dtos.PublicDtos
{
    public class PublicStayDto
    {
        public string HouseId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public string DistrictId { get; set; }
        public string DistrictName { get; set; }
        public string CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string? CategoryIcon { get; set; }
        public decimal PricePerNight { get; set; }
        public double Rating { get; set; }
        public int ReviewCount { get; set; }
        public int GuestCapacity { get; set; }
        public int BedroomCount { get; set; }
        public int BedCount { get; set; }
        public int BathroomCount { get; set; }
        public int SquareMeters { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public List<string> AmenityIds { get; set; } = new();
        public List<string> AmenityNames { get; set; } = new();
        public List<string> Images { get; set; } = new();
        public bool IsFeatured { get; set; }
        public bool IsGuestFavorite { get; set; }
        public string? Badge { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
