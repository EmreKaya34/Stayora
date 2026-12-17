using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.ReviewDtos
{
    public class CreateReviewDto
    {
        [Required(ErrorMessage = "Bir konaklama seçin.")]
        public string HouseId { get; set; }

        [Required(ErrorMessage = "Bir müşteri seçin.")]
        public string AppUserId { get; set; }

        [Required(ErrorMessage = "Yorum zorunludur.")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Yorum 10 ile 1000 karakter arasında olmalıdır.")]
        public string Comment { get; set; }

        [Range(1, 5, ErrorMessage = "Puan 1 ile 5 arasında olmalıdır.")]
        public int Rating { get; set; } = 5;

        public DateTime? CreatedDate { get; set; }

        public string Status { get; set; } = "Pending";
    }
}