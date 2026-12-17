using MYAcademy_AirbnbProject.Dtos.AdminDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IAdminAuthService
    {
        Task<(ResultAdminDto? Admin, string? Error)> LoginAsync(string username, string password);
    }
}
