using System.ComponentModel.DataAnnotations;
using MYAcademy_AirbnbProject.Entities;

namespace MYAcademy_AirbnbProject.Dtos.ReservationDtos
{
    public class CreateReservationDto
    {
        [Required(ErrorMessage = "Bir konaklama seçin.")]
        public string HouseId { get; set; }

        [Required(ErrorMessage = "Bir müşteri seçin.")]
        public string AppUserId { get; set; }

        [Required(ErrorMessage = "Giriş tarihi zorunludur.")]
        [DataType(DataType.Date)]
        public DateTime? CheckInDate { get; set; }

        [Required(ErrorMessage = "Çıkış tarihi zorunludur.")]
        [DataType(DataType.Date)]
        public DateTime? CheckOutDate { get; set; }

        [Range(1, 50, ErrorMessage = "Kişi sayısı en az 1 olmalıdır.")]
        public int GuestCount { get; set; } = 1;

        [Required(ErrorMessage = "Ödeme yöntemi seçin.")]
        public string PaymentMethod { get; set; } = PaymentMethods.Card;

        public string PaymentStatus { get; set; } = PaymentStatuses.Unpaid;

        public string Status { get; set; } = ReservationStatuses.Pending;

        [StringLength(500, ErrorMessage = "Not en fazla 500 karakter olabilir.")]
        public string? Note { get; set; }
    }
}