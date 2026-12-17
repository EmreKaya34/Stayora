using System.Text;
using Microsoft.Extensions.Caching.Memory;
using MYAcademy_AirbnbProject.Dtos.AiDtos;
using MYAcademy_AirbnbProject.Helpers;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class ReviewInsightService : IReviewInsightService
    {
        private const int MaxReviews = 80;

        private readonly IReviewService _reviewService;
        private readonly IAiService _aiService;
        private readonly IMemoryCache _cache;

        public ReviewInsightService(IReviewService reviewService, IAiService aiService, IMemoryCache cache)
        {
            _reviewService = reviewService;
            _aiService = aiService;
            _cache = cache;
        }

        public async Task<AiResult<ReviewInsightDto>> AnalyzeAsync(bool refresh, CancellationToken cancellationToken = default)
        {
            var reviews = (await _reviewService.GetAllReviewsWithDetailsAsync())
                .Where(x => !string.IsNullOrWhiteSpace(x.Comment))
                .OrderByDescending(x => x.CreatedDate)
                .Take(MaxReviews)
                .ToList();

            var cacheKey = $"ai-review-insight:{ContentLocalization.Language}:{reviews.Count}:{reviews.FirstOrDefault()?.ReviewId}";
            if (!refresh && _cache.TryGetValue(cacheKey, out ReviewInsightDto? cached) && cached != null)
                return AiResult<ReviewInsightDto>.Ok(cached);

            var input = new StringBuilder();
            foreach (var r in reviews)
                input.AppendLine($"- {r.Rating}/5 | {r.HouseTitle} ({r.DistrictName}) | {r.CreatedDate:yyyy-MM} | {r.Comment.Replace('\n', ' ')}");

            var instruction =
                "You analyse guest reviews of short-term rental homes in Milan for the admin team. " +
                $"Write every text value in {LanguageName(ContentLocalization.Language)}. " +
                "Return only JSON with this shape: {\"summary\": string (2-3 sentences), \"positivePercent\": int, \"neutralPercent\": int, \"negativePercent\": int, " +
                "\"complaints\": [{\"title\": string, \"detail\": string (mention the homes concerned), \"count\": int}], " +
                "\"strengths\": [string], \"suggestions\": [string]}. " +
                "The three percentages must add up to 100. List at most 5 complaints ordered by count, at most 4 strengths and at most 5 concrete, actionable suggestions. " +
                "Base everything only on the reviews given; do not invent facts.";

            var result = await _aiService.GenerateJsonAsync<ReviewInsightDto>(instruction, input.ToString(), cancellationToken);
            if (!result.Success || result.Data == null) return result;

            result.Data.AnalyzedCount = reviews.Count;
            result.Data.GeneratedAt = DateTime.Now;
            _cache.Set(cacheKey, result.Data, TimeSpan.FromMinutes(30));
            return result;
        }

        private static string LanguageName(string code) => code switch
        {
            "en" => "English",
            "it" => "Italian",
            _ => "Turkish"
        };
    }
}
