using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.AiDtos
{
    public class StayAssistantRequestDto
    {
        [Required(ErrorMessage = "Ne tür bir konaklama aradığınızı yazın.")]
        [StringLength(400, ErrorMessage = "Mesaj en fazla 400 karakter olabilir.")]
        public string Message { get; set; } = "";
    }

    public class StayAssistantResponseDto
    {
        public string Reply { get; set; } = "";
        public List<string> Criteria { get; set; } = new();
        public List<StayAssistantSuggestionDto> Suggestions { get; set; } = new();
    }

    public class StayAssistantSuggestionDto
    {
        public string HouseId { get; set; } = "";
        public string Title { get; set; } = "";
        public string DistrictName { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public decimal PricePerNight { get; set; }
        public double Rating { get; set; }
        public int ReviewCount { get; set; }
        public int GuestCapacity { get; set; }
        public string? ImageUrl { get; set; }
        public string Reason { get; set; } = "";
        public string Url { get; set; } = "";
    }

    public class StayAssistantCriteriaDto
    {
        public List<string> Districts { get; set; } = new();
        public List<string> Categories { get; set; } = new();
        public List<string> Amenities { get; set; } = new();
        public decimal? MaxPrice { get; set; }
        public int? Guests { get; set; }
        public int? MinBedrooms { get; set; }
        public string? CheckIn { get; set; }
        public string? CheckOut { get; set; }
    }

    public class StayAssistantPickDto
    {
        public string Reply { get; set; } = "";
        public List<StayAssistantPickItemDto> Picks { get; set; } = new();
    }

    public class StayAssistantPickItemDto
    {
        public string Id { get; set; } = "";
        public string Reason { get; set; } = "";
    }
}
