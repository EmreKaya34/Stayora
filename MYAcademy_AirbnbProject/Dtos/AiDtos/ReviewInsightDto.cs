namespace MYAcademy_AirbnbProject.Dtos.AiDtos
{
    public class ReviewInsightDto
    {
        public string Summary { get; set; } = "";
        public int PositivePercent { get; set; }
        public int NeutralPercent { get; set; }
        public int NegativePercent { get; set; }
        public List<ReviewInsightItemDto> Complaints { get; set; } = new();
        public List<string> Strengths { get; set; } = new();
        public List<string> Suggestions { get; set; } = new();
        public int AnalyzedCount { get; set; }
        public DateTime GeneratedAt { get; set; }
    }

    public class ReviewInsightItemDto
    {
        public string Title { get; set; } = "";
        public string Detail { get; set; } = "";
        public int Count { get; set; }
    }
}
