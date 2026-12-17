using MYAcademy_AirbnbProject.Dtos.AppUserDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IAppUserService
    {
        Task<List<ResultAppUserDto>> GetAllAppUsersAsync();
        Task<List<ResultCustomerWithStatsDto>> GetAllCustomersWithStatsAsync();
        Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id);
        Task<bool> EmailExistsAsync(string email, string? exceptAppUserId = null);   
        Task CreateAppUserAsync(CreateAppUserDto createAppUserDto);
        Task<bool> UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto);           
        Task<bool> DeleteAppUserAsync(string id);                                 
        Task ToggleActiveAsync(string id);
    }
}