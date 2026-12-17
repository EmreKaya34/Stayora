using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.AppUserDtos
{
    public class UpdateAppUserDto
    {
        public string AppUserId { get; set; }

        [Required(ErrorMessage = "Ad zorunludur.")]
        [StringLength(40, ErrorMessage = "Ad en fazla 40 karakter olabilir.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [StringLength(40, ErrorMessage = "Soyad en fazla 40 karakter olabilir.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [StringLength(100, ErrorMessage = "E-posta en fazla 100 karakter olabilir.")]
        public string Email { get; set; }

        [StringLength(30, ErrorMessage = "Telefon en fazla 30 karakter olabilir.")]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Ülke zorunludur.")]
        [StringLength(60, ErrorMessage = "Ülke en fazla 60 karakter olabilir.")]
        public string Country { get; set; }

        [Url(ErrorMessage = "Geçerli bir profil görseli adresi girin.")]
        public string? ProfileImageUrl { get; set; }

        public bool IsActive { get; set; }
    }
}