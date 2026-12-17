using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.HouseDtos
{
    public class UpdateHouseDto : IHouseFormDto
    {
        public string HouseId { get; set; }

        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(80, ErrorMessage = "Başlık en fazla 80 karakter olabilir.")]
        public string Title { get; set; }

        [StringLength(2000, ErrorMessage = "Açıklama en fazla 2000 karakter olabilir.")]
        public string? Description { get; set; }
        [StringLength(80, ErrorMessage = "Başlık en fazla 80 karakter olabilir.")]
        public string? TitleEn { get; set; }

        [StringLength(80, ErrorMessage = "Başlık en fazla 80 karakter olabilir.")]
        public string? TitleIt { get; set; }

        [StringLength(2000, ErrorMessage = "Açıklama en fazla 2000 karakter olabilir.")]
        public string? DescriptionEn { get; set; }

        [StringLength(2000, ErrorMessage = "Açıklama en fazla 2000 karakter olabilir.")]
        public string? DescriptionIt { get; set; }


        [Required(ErrorMessage = "Bir kategori seçin.")]
        public string CategoryId { get; set; }

        [Required(ErrorMessage = "Bir bölge seçin.")]
        public string DistrictId { get; set; }

        public List<string> AmenityIds { get; set; } = new();

        [Required(ErrorMessage = "Adres zorunludur.")]
        [StringLength(150, ErrorMessage = "Adres en fazla 150 karakter olabilir.")]
        public string Address { get; set; }

        [Range(-90, 90, ErrorMessage = "Enlem -90 ile 90 arasında olmalıdır.")]
        public double Latitude { get; set; }

        [Range(-180, 180, ErrorMessage = "Boylam -180 ile 180 arasında olmalıdır.")]
        public double Longitude { get; set; }

        [Range(typeof(decimal), "1", "100000", ErrorMessage = "Gecelik fiyat 1 ile 100.000 arasında olmalıdır.")]
        public decimal PricePerNight { get; set; }

        [Range(1, 20, ErrorMessage = "Misafir kapasitesi 1 ile 20 arasında olmalıdır.")]
        public int GuestCapacity { get; set; }

        [Range(0, 20, ErrorMessage = "Yatak odası sayısı 0 ile 20 arasında olmalıdır.")]
        public int BedroomCount { get; set; }

        [Range(1, 30, ErrorMessage = "Yatak sayısı 1 ile 30 arasında olmalıdır.")]
        public int BedCount { get; set; }

        [Range(1, 20, ErrorMessage = "Banyo sayısı 1 ile 20 arasında olmalıdır.")]
        public int BathroomCount { get; set; }

        [Range(10, 2000, ErrorMessage = "Alan 10 ile 2000 m² arasında olmalıdır.")]
        public int SquareMeters { get; set; }

        [Url(ErrorMessage = "Geçerli bir kapak görseli adresi girin.")]
        public string? ImageUrl { get; set; }
        public List<string> Images { get; set; } = new();

        public bool IsPublished { get; set; }

        public bool IsFeatured { get; set; }
    }
}
