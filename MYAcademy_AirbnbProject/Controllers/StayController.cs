using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirbnbProject.Dtos.AiDtos;
using MYAcademy_AirbnbProject.Dtos.PublicDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class StayController : Controller
    {
        private readonly IPublicService _publicService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IStayAssistantService _stayAssistantService;

        public StayController(IPublicService publicService, IStringLocalizer<SharedResource> localizer, IStayAssistantService stayAssistantService)
        {
            _publicService = publicService;
            _localizer = localizer;
            _stayAssistantService = stayAssistantService;
        }

        [HttpGet("konaklamalar")]
        public async Task<IActionResult> Index()
        {
            var value = await _publicService.GetListingAsync();
            return View(value);
        }

        [HttpGet("konaklama/{id}")]
        public async Task<IActionResult> Detail(string id)
        {
            var value = await _publicService.GetStayDetailAsync(id);
            if (value == null)
                Response.StatusCode = StatusCodes.Status404NotFound;
            return View(value);
        }

        [HttpPost("konaklama/{id}/talep")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookingRequest(string id, PublicBookingRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                var invalid = ModelState
                    .Where(x => x.Value!.Errors.Any())
                    .ToDictionary(x => x.Key, x => x.Value!.Errors.First().ErrorMessage);
                return BadRequest(new { errors = invalid });
            }

            var errors = await _publicService.CreateBookingRequestAsync(id, dto);
            if (errors.Any())
                return BadRequest(new { errors });

            return Ok(new { message = _localizer["Rezervasyon talebiniz alındı. Ekibimiz talebinizi inceleyip onayladığında rezervasyonunuz kesinleşir."].Value });
        }

        [HttpPost("asistan")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Assistant(StayAssistantRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { ok = false, error = ModelState.Values.SelectMany(x => x.Errors).First().ErrorMessage });

            var result = await _stayAssistantService.SuggestAsync(dto.Message.Trim(), HttpContext.RequestAborted);
            if (!result.Success || result.Data == null)
                return Json(new { ok = false, error = _localizer[result.Error ?? ""].Value });
            return Json(new { ok = true, data = result.Data });
        }
    }
}
