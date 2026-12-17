using MYAcademy_AirbnbProject.Dtos.AiDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IReviewInsightService
    {
        Task<AiResult<ReviewInsightDto>> AnalyzeAsync(bool refresh, CancellationToken cancellationToken = default);
    }
}
