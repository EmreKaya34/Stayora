using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize]
    public class HouseController : Controller
    {
        private readonly IHouseService _houseService;
        private readonly ICategoryService _categoryService;
        private readonly IDistrictService _districtService;
        private readonly IAmenityService _amenityService;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public HouseController(IHouseService houseService, ICategoryService categoryService,
            IDistrictService districtService, IAmenityService amenityService, IMapper mapper, IStringLocalizer<SharedResource> localizer)
        {
            _houseService = houseService;
            _categoryService = categoryService;
            _districtService = districtService;
            _amenityService = amenityService;
            _mapper = mapper;
            _localizer = localizer;
        }

        // Form açılırken (ve doğrulama hatasıyla geri dönerken) seçim listelerini doldurur
        private async Task LoadFormOptionsAsync()
        {
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Districts = await _districtService.GetAllDistrictsAsync();
            ViewBag.Amenities = await _amenityService.GetAllAmenitiesAsync();
        }

        public async Task<IActionResult> HouseList()
        {
            var values = await _houseService.GetAllHousesWithDetailsAsync();
            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> CreateHouse()
        {
            await LoadFormOptionsAsync();
            return View(new CreateHouseDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateHouse(CreateHouseDto createHouseDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadFormOptionsAsync();
                return View(createHouseDto);
            }

            await _houseService.CreateHouseAsync(createHouseDto);
            TempData["Success"] = _localizer["{0} eklendi.", createHouseDto.Title].Value;
            return RedirectToAction(nameof(HouseList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateHouse(string id)
        {
            var value = await _houseService.GetByIdHouseAsync(id);
            if (value == null)
            {
                TempData["Error"] = _localizer["Konaklama bulunamadı."].Value;
                return RedirectToAction(nameof(HouseList));
            }

            await LoadFormOptionsAsync();
            return View(_mapper.Map<UpdateHouseDto>(value));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateHouse(UpdateHouseDto updateHouseDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadFormOptionsAsync();
                return View(updateHouseDto);
            }

            var updated = await _houseService.UpdateHouseAsync(updateHouseDto);
            if (!updated)
            {
                TempData["Error"] = _localizer["Konaklama bulunamadı."].Value;
                return RedirectToAction(nameof(HouseList));
            }

            TempData["Success"] = _localizer["{0} güncellendi.", updateHouseDto.Title].Value;
            return RedirectToAction(nameof(HouseList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteHouse(string id)
        {
            var deleted = await _houseService.DeleteHouseAsync(id);

            if (deleted) TempData["Success"] = _localizer["Konaklama silindi."].Value;
            else TempData["Error"] = _localizer["Konaklama silinemedi. Rezervasyonu veya yorumu olan konaklamalar silinemez; yayından kaldırabilirsiniz."].Value;

            return RedirectToAction(nameof(HouseList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TogglePublished(string id)
        {
            await _houseService.TogglePublishedAsync(id);
            return RedirectToAction(nameof(HouseList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFeatured(string id)
        {
            await _houseService.ToggleFeaturedAsync(id);
            return RedirectToAction(nameof(HouseList));
        }
    }
}
