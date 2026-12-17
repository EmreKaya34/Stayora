using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly IHouseService _houseService;
        private readonly IAppUserService _appUserService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IReviewInsightService _reviewInsightService;

        public ReviewController(IReviewService reviewService, IHouseService houseService, IAppUserService appUserService, IStringLocalizer<SharedResource> localizer, IReviewInsightService reviewInsightService)
        {
            _reviewService = reviewService;
            _houseService = houseService;
            _appUserService = appUserService;
            _localizer = localizer;
            _reviewInsightService = reviewInsightService;
        }
        private async Task LoadFormOptionsAsync()
        {
            ViewBag.Houses = (await _houseService.GetAllHousesAsync()).OrderBy(x => x.Title).ToList();
            ViewBag.Customers = (await _appUserService.GetAllAppUsersAsync()).OrderBy(x => x.FirstName).ThenBy(x => x.LastName).ToList();
        }

        public async Task<IActionResult> ReviewList()
        {
            var values = await _reviewService.GetAllReviewsWithDetailsAsync();  
            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> CreateReview()
        {
            await LoadFormOptionsAsync();
            return View(new CreateReviewDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateReview(CreateReviewDto createReviewDto)
        {
            if (ModelState.IsValid && await _houseService.GetByIdHouseAsync(createReviewDto.HouseId) == null)
                ModelState.AddModelError(nameof(createReviewDto.HouseId), _localizer["Seçilen konaklama bulunamadı."].Value);
            if (ModelState.IsValid && await _appUserService.GetByIdAppUserAsync(createReviewDto.AppUserId) == null)
                ModelState.AddModelError(nameof(createReviewDto.AppUserId), _localizer["Seçilen müşteri bulunamadı."].Value);

            if (!ModelState.IsValid)
            {
                await LoadFormOptionsAsync();
                return View(createReviewDto);
            }

            await _reviewService.CreateReviewAsync(createReviewDto);
            TempData["Success"] = _localizer["Değerlendirme eklendi."].Value;
            return RedirectToAction(nameof(ReviewList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetStatus(string id, string status)
        {
            var ok = await _reviewService.SetStatusAsync(id, status);

            if (ok) TempData["Success"] = _localizer["Değerlendirme durumu: {0}.", _localizer[ReviewStatuses.Label(status)]].Value;
            else TempData["Error"] = _localizer["Değerlendirme bulunamadı."].Value;

            return RedirectToAction(nameof(ReviewList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReview(string id)
        {
            var deleted = await _reviewService.DeleteReviewAsync(id);

            if (deleted) TempData["Success"] = _localizer["Değerlendirme silindi."].Value;
            else TempData["Error"] = _localizer["Değerlendirme bulunamadı."].Value;

            return RedirectToAction(nameof(ReviewList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AiInsights(bool refresh = false)
        {
            var result = await _reviewInsightService.AnalyzeAsync(refresh, HttpContext.RequestAborted);
            if (!result.Success || result.Data == null)
                return Json(new { ok = false, error = _localizer[result.Error ?? ""].Value });
            return Json(new { ok = true, data = result.Data });
        }
    }
}