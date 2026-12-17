namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IReservationReportService
    {
        Task<byte[]> CreateExcelAsync(IReadOnlyCollection<string> reservationIds);
    }
}
