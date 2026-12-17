using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirbnbProject.Dtos.CategoryDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public CategoryController(ICategoryService categoryService, IMapper mapper, IStringLocalizer<SharedResource> localizer)
        {
            _categoryService = categoryService;
            _mapper = mapper;
            _localizer = localizer;
        }

        public async Task<IActionResult> CategoryList()
        {
            var values = await _categoryService.GetAllCategoriesWithStatsAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateCategory()
        {
            return View(new CreateCategoryDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto createCategoryDto)
        {
            if (!ModelState.IsValid) return View(createCategoryDto);

            await _categoryService.CreateCategoryAsync(createCategoryDto);
            TempData["Success"] = _localizer["{0} kategorisi eklendi.", createCategoryDto.CategoryName].Value;
            return RedirectToAction(nameof(CategoryList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateCategory(string id)
        {
            var value = await _categoryService.GetByIdCategoryAsync(id);
            if (value == null)
            {
                TempData["Error"] = _localizer["Kategori bulunamadı."].Value;
                return RedirectToAction(nameof(CategoryList));
            }

            return View(_mapper.Map<UpdateCategoryDto>(value));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryDto updateCategoryDto)
        {
            if (!ModelState.IsValid) return View(updateCategoryDto);

            var updated = await _categoryService.UpdateCategoryAsync(updateCategoryDto);
            if (!updated)
            {
                TempData["Error"] = _localizer["Kategori bulunamadı."].Value;
                return RedirectToAction(nameof(CategoryList));
            }

            TempData["Success"] = _localizer["{0} kategorisi güncellendi.", updateCategoryDto.CategoryName].Value;
            return RedirectToAction(nameof(CategoryList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategory(string id)
        {
            var deleted = await _categoryService.DeleteCategoryAsync(id);

            if (deleted) TempData["Success"] = _localizer["Kategori silindi."].Value;
            else TempData["Error"] = _localizer["Kategori silinemedi. İçinde konaklama olan kategoriler silinemez; sadece pasife alabilirsiniz."].Value;

            return RedirectToAction(nameof(CategoryList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(string id)
        {
            await _categoryService.ToggleActiveAsync(id);
            return RedirectToAction(nameof(CategoryList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleShowcase(string id)
        {
            await _categoryService.ToggleShowcaseAsync(id);
            return RedirectToAction(nameof(CategoryList));
        }
    }
}