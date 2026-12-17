using MYAcademy_AirbnbProject.Dtos.HouseDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IHouseService
    {
        Task<List<ResultHouseDto>> GetAllHousesAsync();
        Task<List<ResultHouseWithDetailsDto>> GetAllHousesWithDetailsAsync();
        Task<GetByIdHouseDto> GetByIdHouseAsync(string id);
        Task CreateHouseAsync(CreateHouseDto createHouseDto);
        Task<bool> UpdateHouseAsync(UpdateHouseDto updateHouseDto);   // Bulunamazsa false
        Task<bool> DeleteHouseAsync(string id);                       // Rezervasyonu/yorumu varsa veya bulunamazsa false
        Task TogglePublishedAsync(string id);
        Task ToggleFeaturedAsync(string id);
    }
}
