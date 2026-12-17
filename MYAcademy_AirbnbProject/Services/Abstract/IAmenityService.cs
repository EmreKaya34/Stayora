using MYAcademy_AirbnbProject.Dtos.AmenityDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IAmenityService
    {
        Task<List<ResultAmenityDto>> GetAllAmenitiesAsync();
        Task<List<ResultAmenityWithUsageDto>> GetAllAmenitiesWithUsageAsync();
        Task<GetByIdAmenityDto> GetByIdAmenityAsync(string id);
        Task CreateAmenityAsync(CreateAmenityDto createAmenityDto);
        Task<bool> UpdateAmenityAsync(UpdateAmenityDto updateAmenityDto);   
        Task<bool> DeleteAmenityAsync(string id);                    
        Task ToggleActiveAsync(string id);
    }
}