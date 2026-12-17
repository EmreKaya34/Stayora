using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirbnbProject.Dtos.AmenityDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize]
    public class AmenityController : Controller
    {
        private readonly IAmenityService _amenityService;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public AmenityController(IAmenityService amenityService, IMapper mapper, IStringLocalizer<SharedResource> localizer)
        {
            _amenityService = amenityService;
            _mapper = mapper;
            _localizer = localizer;
        }

        public async Task<IActionResult> AmenityList()
        {
            var values = await _amenityService.GetAllAmenitiesWithUsageAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateAmenity()
        {
            return View(new CreateAmenityDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAmenity(CreateAmenityDto createAmenityDto)
        {
            if (!ModelState.IsValid) return View(createAmenityDto);

            await _amenityService.CreateAmenityAsync(createAmenityDto);
            TempData["Success"] = _localizer["{0} olanağı eklendi.", createAmenityDto.AmenityName].Value;
            return RedirectToAction(nameof(AmenityList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateAmenity(string id)
        {
            var value = await _amenityService.GetByIdAmenityAsync(id);
            if (value == null)
            {
                TempData["Error"] = _localizer["Olanak bulunamadı."].Value;
                return RedirectToAction(nameof(AmenityList));
            }

            return View(_mapper.Map<UpdateAmenityDto>(value));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAmenity(UpdateAmenityDto updateAmenityDto)
        {
            if (!ModelState.IsValid) return View(updateAmenityDto);

            var updated = await _amenityService.UpdateAmenityAsync(updateAmenityDto);
            if (!updated)
            {
                TempData["Error"] = _localizer["Olanak bulunamadı."].Value;
                return RedirectToAction(nameof(AmenityList));
            }

            TempData["Success"] = _localizer["{0} olanağı güncellendi.", updateAmenityDto.AmenityName].Value;
            return RedirectToAction(nameof(AmenityList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAmenity(string id)
        {
            var deleted = await _amenityService.DeleteAmenityAsync(id);

            if (deleted) TempData["Success"] = _localizer["Olanak silindi."].Value;
            else TempData["Error"] = _localizer["Olanak silinemedi. Konaklamalarda kullanılan olanaklar silinemez; sadece pasife alabilirsiniz."].Value;

            return RedirectToAction(nameof(AmenityList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(string id)
        {
            await _amenityService.ToggleActiveAsync(id);
            return RedirectToAction(nameof(AmenityList));
        }
    }
}