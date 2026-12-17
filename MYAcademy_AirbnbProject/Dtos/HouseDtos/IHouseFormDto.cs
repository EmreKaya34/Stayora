namespace MYAcademy_AirbnbProject.Dtos.HouseDtos
{
    // Ekleme ve düzenleme formunun ortak alanları.
    // CreateHouseDto ve UpdateHouseDto bu arayüzü uygular; böylece form alanları tek bir partial view'da
    // (_HouseFormFields) yazılır, iki sayfada tekrar edilmez.
    public interface IHouseFormDto
    {
        string Title { get; set; }
        string? Description { get; set; }
        string? TitleEn { get; set; }
        string? TitleIt { get; set; }
        string? DescriptionEn { get; set; }
        string? DescriptionIt { get; set; }
        string CategoryId { get; set; }
        string DistrictId { get; set; }
        List<string> AmenityIds { get; set; }
        string Address { get; set; }
        double Latitude { get; set; }
        double Longitude { get; set; }
        decimal PricePerNight { get; set; }
        int GuestCapacity { get; set; }
        int BedroomCount { get; set; }
        int BedCount { get; set; }
        int BathroomCount { get; set; }
        int SquareMeters { get; set; }
        string? ImageUrl { get; set; }
        List<string> Images { get; set; }
        bool IsPublished { get; set; }
        bool IsFeatured { get; set; }
    }
}
