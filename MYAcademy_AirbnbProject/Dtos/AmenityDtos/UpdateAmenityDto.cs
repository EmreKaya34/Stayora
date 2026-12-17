using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.AmenityDtos
{
    public class UpdateAmenityDto
    {
        public string AmenityId { get; set; }

        [Required(ErrorMessage = "Olanak adı zorunludur.")]
        [StringLength(40, ErrorMessage = "Olanak adı en fazla 40 karakter olabilir.")]
        public string AmenityName { get; set; }
        [StringLength(40, ErrorMessage = "Olanak adı en fazla 40 karakter olabilir.")]
        public string? AmenityNameEn { get; set; }

        [StringLength(40, ErrorMessage = "Olanak adı en fazla 40 karakter olabilir.")]
        public string? AmenityNameIt { get; set; }


        [Required(ErrorMessage = "Bir ikon seçin.")]
        public string Icon { get; set; }

        public bool IsActive { get; set; }
    }
}