using MYAcademy_AirbnbProject.Dtos.AiDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IStayAssistantService
    {
        Task<AiResult<StayAssistantResponseDto>> SuggestAsync(string message, CancellationToken cancellationToken = default);
    }
}
