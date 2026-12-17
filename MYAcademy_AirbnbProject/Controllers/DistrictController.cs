using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirbnbProject.Dtos.DistrictDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize]
    public class DistrictController : Controller
    {
        private readonly IDistrictService _districtService;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public DistrictController(IDistrictService districtService, IMapper mapper, IStringLocalizer<SharedResource> localizer)
        {
            _districtService = districtService;
            _mapper = mapper;
            _localizer = localizer;
        }

        public async Task<IActionResult> DistrictList()
        {
            var values = await _districtService.GetAllDistrictsWithStatsAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateDistrict()
        {
            return View(new CreateDistrictDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDistrict(CreateDistrictDto createDistrictDto)
        {
            // Doğrulama hatası varsa formu girilen değerlerle geri göster
            if (!ModelState.IsValid) return View(createDistrictDto);

            await _districtService.CreateDistrictAsync(createDistrictDto);
            TempData["Success"] = _localizer["{0} bölgesi eklendi.", createDistrictDto.DistrictName].Value;
            return RedirectToAction(nameof(DistrictList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateDistrict(string id)
        {
            var value = await _districtService.GetByIdDistrictAsync(id);
            if (value == null)
            {
                // Geçersiz ID: hata sayfası yerine listeye dön
                TempData["Error"] = _localizer["Bölge bulunamadı."].Value;
                return RedirectToAction(nameof(DistrictList));
            }

            return View(_mapper.Map<UpdateDistrictDto>(value));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateDistrict(UpdateDistrictDto updateDistrictDto)
        {
            if (!ModelState.IsValid) return View(updateDistrictDto);

            var updated = await _districtService.UpdateDistrictAsync(updateDistrictDto);
            if (!updated)
            {
                TempData["Error"] = _localizer["Bölge bulunamadı."].Value;
                return RedirectToAction(nameof(DistrictList));
            }
            TempData["Success"] = _localizer["{0} bölgesi güncellendi.", updateDistrictDto.DistrictName].Value;
            return RedirectToAction(nameof(DistrictList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDistrict(string id)
        {
            var deleted = await _districtService.DeleteDistrictAsync(id);

            if (deleted) TempData["Success"] = _localizer["Bölge silindi."].Value;
            else TempData["Error"] = _localizer["Bölge silinemedi. İçinde konaklama olan bölgeler silinemez; önce konaklamaları başka bölgeye taşıyın."].Value;

            return RedirectToAction(nameof(DistrictList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleShowcase(string id)
        {
            await _districtService.ToggleShowcaseAsync(id);
            return RedirectToAction(nameof(DistrictList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(string id)
        {
            await _districtService.ToggleActiveAsync(id);
            return RedirectToAction(nameof(DistrictList));
        }
    }
}