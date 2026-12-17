using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.DistrictDtos
{
    public class UpdateDistrictDto
    {
        public string DistrictId { get; set; }

        [Required(ErrorMessage = "Bölge adı zorunludur.")]
        [StringLength(40, ErrorMessage = "Bölge adı en fazla 40 karakter olabilir.")]
        public string DistrictName { get; set; }

        [StringLength(400, ErrorMessage = "Açıklama en fazla 400 karakter olabilir.")]
        public string? Description { get; set; }
        [StringLength(400, ErrorMessage = "Açıklama en fazla 400 karakter olabilir.")]
        public string? DescriptionEn { get; set; }

        [StringLength(400, ErrorMessage = "Açıklama en fazla 400 karakter olabilir.")]
        public string? DescriptionIt { get; set; }


        [Url(ErrorMessage = "Geçerli bir görsel adresi girin.")]
        public string? ImageUrl { get; set; }

        [Range(-90, 90, ErrorMessage = "Enlem -90 ile 90 arasında olmalıdır.")]
        public double Latitude { get; set; }

        [Range(-180, 180, ErrorMessage = "Boylam -180 ile 180 arasında olmalıdır.")]
        public double Longitude { get; set; }

        public bool IsShowcase { get; set; }

        public bool IsActive { get; set; }
    }
}