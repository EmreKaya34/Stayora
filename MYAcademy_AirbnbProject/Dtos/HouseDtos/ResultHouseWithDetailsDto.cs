namespace MYAcademy_AirbnbProject.Dtos.HouseDtos
{
    // Liste sayfası için: ID'ler yerine ilişkili adlar ve hesaplanan istatistikler
    public class ResultHouseWithDetailsDto
    {
        public string HouseId { get; set; }
        public string Title { get; set; }
        public string Address { get; set; }
        public decimal PricePerNight { get; set; }
        public int GuestCapacity { get; set; }
        public int BedroomCount { get; set; }
        public int BedCount { get; set; }
        public int BathroomCount { get; set; }
        public int SquareMeters { get; set; }
        public string? ImageUrl { get; set; }
        public int ImageCount { get; set; }
        public bool IsPublished { get; set; }
        public bool IsFeatured { get; set; }
        public DateTime CreatedDate { get; set; }

        // İlişkili veriler (House → Category, District, Amenities)
        public string CategoryId { get; set; }
        public string CategoryName { get; set; }      // Kategori bulunamazsa "Silinmiş kategori"
        public string? CategoryIcon { get; set; }
        public string DistrictId { get; set; }
        public string DistrictName { get; set; }      // Bölge bulunamazsa "Silinmiş bölge"
        public List<string> AmenityNames { get; set; } = new();

        // Rezervasyon ve yorumlardan hesaplananlar
        public int ReservationCount { get; set; }     // İptal hariç
        public decimal Revenue { get; set; }          // Ödenmiş, iptal olmayan
        public double AverageRating { get; set; }     // Onaylı yorumlar
        public int ReviewCount { get; set; }
    }
}
