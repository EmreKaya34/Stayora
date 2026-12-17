using MYAcademy_AirbnbProject.Dtos.CategoryDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface ICategoryService
    {
        Task<List<ResultCategoryDto>> GetAllCategoriesAsync();
        Task<List<ResultCategoryWithStatsDto>> GetAllCategoriesWithStatsAsync();
        Task<GetByIdCategoryDto> GetByIdCategoryAsync(string id);
        Task CreateCategoryAsync(CreateCategoryDto createCategoryDto);
        Task<bool> UpdateCategoryAsync(UpdateCategoryDto updateCategoryDto);   
        Task<bool> DeleteCategoryAsync(string id);                        
        Task ToggleActiveAsync(string id);
        Task ToggleShowcaseAsync(string id);
    }
}