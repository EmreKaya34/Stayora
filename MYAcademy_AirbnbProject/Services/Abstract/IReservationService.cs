using MYAcademy_AirbnbProject.Dtos.ReservationDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IReservationService
    {
        Task<List<ResultReservationWithDetailsDto>> GetAllReservationsWithDetailsAsync();
        Task<GetByIdReservationDto?> GetByIdReservationAsync(string id);
        Task<Dictionary<string, string>> ValidateReservationAsync(CreateReservationDto dto, string? excludeReservationId = null);
        Task<Dictionary<string, string>> CreateReservationAsync(CreateReservationDto dto);
        Task<Dictionary<string, string>> UpdateReservationAsync(UpdateReservationDto dto);
        Task<string?> SetStatusAsync(string id, string status);
        Task<string?> UpdateStatusAsync(string id, string status, string? paymentStatus);
        Task<bool> SetNoteAsync(string id, string? note);
        Task<Dictionary<string, int>> GetStatusCountsAsync();
        Task<bool> DeleteReservationAsync(string id);
        Task<int> CloseExpiredReservationsAsync();
    }
}