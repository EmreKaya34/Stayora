using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.PublicDtos
{
    public class PublicBookingRequestDto
    {
        [Required(ErrorMessage = "Giriş tarihi zorunludur.")]
        public DateTime? CheckInDate { get; set; }

        [Required(ErrorMessage = "Çıkış tarihi zorunludur.")]
        public DateTime? CheckOutDate { get; set; }

        [Range(1, 50, ErrorMessage = "Misafir sayısı en az 1 olmalıdır.")]
        public int GuestCount { get; set; } = 1;

        [Required(ErrorMessage = "Adınızı yazın.")]
        [StringLength(40, ErrorMessage = "Ad en fazla 40 karakter olabilir.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Soyadınızı yazın.")]
        [StringLength(40, ErrorMessage = "Soyad en fazla 40 karakter olabilir.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "E-posta adresinizi yazın.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi yazın.")]
        [StringLength(100)]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Geçerli bir telefon numarası yazın.")]
        [StringLength(30)]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Ülkenizi yazın.")]
        [StringLength(60)]
        public string Country { get; set; }

        [Required(ErrorMessage = "Ödeme yöntemi seçin.")]
        public string PaymentMethod { get; set; }

        [StringLength(500, ErrorMessage = "Not en fazla 500 karakter olabilir.")]
        public string? Note { get; set; }
    }
}
