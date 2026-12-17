using MYAcademy_AirbnbProject.Dtos.DistrictDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IDistrictService
    {
        Task<List<ResultDistrictDto>> GetAllDistrictsAsync();
        Task<List<ResultDistrictWithStatsDto>> GetAllDistrictsWithStatsAsync();
        Task<GetByIdDistrictDto> GetByIdDistrictAsync(string id);
        Task CreateDistrictAsync(CreateDistrictDto createDistrictDto);
        Task<bool> DeleteDistrictAsync(string id);  
        Task ToggleShowcaseAsync(string id);
        Task ToggleActiveAsync(string id);
        Task<bool> UpdateDistrictAsync(UpdateDistrictDto updateDistrictDto);
    }
}