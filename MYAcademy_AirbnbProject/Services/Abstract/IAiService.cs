using MYAcademy_AirbnbProject.Dtos.AiDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IAiService
    {
        bool IsConfigured { get; }
        Task<AiResult<T>> GenerateJsonAsync<T>(string instruction, string input, CancellationToken cancellationToken = default);
    }
}
