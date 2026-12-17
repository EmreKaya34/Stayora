using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirbnbProject.Dtos.AppUserDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize]
    public class AppUserController : Controller
    {
        private readonly IAppUserService _appUserService;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public AppUserController(IAppUserService appUserService, IMapper mapper, IStringLocalizer<SharedResource> localizer)
        {
            _appUserService = appUserService;
            _mapper = mapper;
            _localizer = localizer;
        }

        public async Task<IActionResult> AppUserList()
        {
            var values = await _appUserService.GetAllCustomersWithStatsAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateAppUser()
        {
            return View(new CreateAppUserDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAppUser(CreateAppUserDto createAppUserDto)
        {
            if (ModelState.IsValid && await _appUserService.EmailExistsAsync(createAppUserDto.Email))
                ModelState.AddModelError(nameof(createAppUserDto.Email), _localizer["Bu e-posta adresiyle kayıtlı bir müşteri zaten var."].Value);

            if (!ModelState.IsValid) return View(createAppUserDto);

            await _appUserService.CreateAppUserAsync(createAppUserDto);
            TempData["Success"] = _localizer["{0} {1} eklendi.", createAppUserDto.FirstName, createAppUserDto.LastName].Value;
            return RedirectToAction(nameof(AppUserList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateAppUser(string id)
        {
            var value = await _appUserService.GetByIdAppUserAsync(id);
            if (value == null)
            {
                TempData["Error"] = _localizer["Müşteri bulunamadı."].Value;
                return RedirectToAction(nameof(AppUserList));
            }

            return View(_mapper.Map<UpdateAppUserDto>(value));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAppUser(UpdateAppUserDto updateAppUserDto)
        {
            if (ModelState.IsValid && await _appUserService.EmailExistsAsync(updateAppUserDto.Email, updateAppUserDto.AppUserId))
                ModelState.AddModelError(nameof(updateAppUserDto.Email), _localizer["Bu e-posta adresiyle kayıtlı başka bir müşteri var."].Value);

            if (!ModelState.IsValid) return View(updateAppUserDto);

            var updated = await _appUserService.UpdateAppUserAsync(updateAppUserDto);
            if (!updated)
            {
                TempData["Error"] = _localizer["Müşteri bulunamadı."].Value;
                return RedirectToAction(nameof(AppUserList));
            }

            TempData["Success"] = _localizer["{0} {1} güncellendi.", updateAppUserDto.FirstName, updateAppUserDto.LastName].Value;
            return RedirectToAction(nameof(AppUserList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAppUser(string id)
        {
            var deleted = await _appUserService.DeleteAppUserAsync(id);

            if (deleted) TempData["Success"] = _localizer["Müşteri silindi."].Value;
            else TempData["Error"] = _localizer["Müşteri silinemedi. Rezervasyonu veya yorumu olan müşteriler silinemez; pasife alabilirsiniz."].Value;

            return RedirectToAction(nameof(AppUserList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(string id)
        {
            await _appUserService.ToggleActiveAsync(id);
            return RedirectToAction(nameof(AppUserList));
        }
    }
}