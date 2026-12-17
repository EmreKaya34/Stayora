using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize]
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly IHouseService _houseService;
        private readonly IAppUserService _appUserService;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IReservationReportService _reportService;

        public ReservationController(IReservationService reservationService, IHouseService houseService, IAppUserService appUserService, IMapper mapper, IStringLocalizer<SharedResource> localizer, IReservationReportService reportService)
        {
            _reservationService = reservationService;
            _houseService = houseService;
            _appUserService = appUserService;
            _mapper = mapper;
            _localizer = localizer;
            _reportService = reportService;
        }

        private async Task LoadFormOptionsAsync()
        {
            ViewBag.Houses = (await _houseService.GetAllHousesWithDetailsAsync()).OrderBy(x => x.Title).ToList();
            ViewBag.Customers = (await _appUserService.GetAllAppUsersAsync()).OrderBy(x => x.FirstName).ThenBy(x => x.LastName).ToList();
        }

        private void AddErrors(Dictionary<string, string> errors)
        {
            foreach (var error in errors)
                ModelState.AddModelError(error.Key, error.Value);
        }

        public async Task<IActionResult> ReservationList()
        {
            var values = await _reservationService.GetAllReservationsWithDetailsAsync();
            return View(values);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExportExcel(string? ids)
        {
            var selected = (ids ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var file = await _reportService.CreateExcelAsync(selected);
            return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"stayora-{_localizer["rezervasyonlar-dosya"].Value}-{DateTime.Today:yyyy-MM-dd}.xlsx");
        }

        public async Task<IActionResult> Calendar()
        {
            ViewBag.Houses = (await _houseService.GetAllHousesWithDetailsAsync()).OrderBy(x => x.Title).ToList();
            var values = await _reservationService.GetAllReservationsWithDetailsAsync();
            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> CreateReservation(string? houseId)
        {
            await LoadFormOptionsAsync();
            return View(new CreateReservationDto
            {
                HouseId = houseId,
                CheckInDate = DateTime.Today.AddDays(1),
                CheckOutDate = DateTime.Today.AddDays(4)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateReservation(CreateReservationDto createReservationDto)
        {
            if (ModelState.IsValid)
                AddErrors(await _reservationService.CreateReservationAsync(createReservationDto));

            if (!ModelState.IsValid)
            {
                await LoadFormOptionsAsync();
                return View(createReservationDto);
            }

            TempData["Success"] = _localizer["Rezervasyon oluşturuldu."].Value;
            return RedirectToAction(nameof(ReservationList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateReservation(string id)
        {
            var value = await _reservationService.GetByIdReservationAsync(id);
            if (value == null)
            {
                TempData["Error"] = _localizer["Rezervasyon bulunamadı."].Value;
                return RedirectToAction(nameof(ReservationList));
            }

            await LoadFormOptionsAsync();
            return View(_mapper.Map<UpdateReservationDto>(value));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateReservation(UpdateReservationDto updateReservationDto)
        {
            if (ModelState.IsValid)
            {
                var errors = await _reservationService.UpdateReservationAsync(updateReservationDto);
                if (errors.ContainsKey(""))
                {
                    TempData["Error"] = errors[""];
                    return RedirectToAction(nameof(ReservationList));
                }
                AddErrors(errors);
            }

            if (!ModelState.IsValid)
            {
                await LoadFormOptionsAsync();
                return View(updateReservationDto);
            }

            TempData["Success"] = _localizer["Rezervasyon güncellendi."].Value;
            TempData["Highlight"] = updateReservationDto.ReservationId;
            return RedirectToAction(nameof(ReservationList));
        }

        [HttpGet]
        public async Task<IActionResult> CheckAvailability(CreateReservationDto dto, string? excludeId)
        {
            var errors = await _reservationService.ValidateReservationAsync(dto, string.IsNullOrWhiteSpace(excludeId) ? null : excludeId);
            return Json(errors);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(string id, string status, string? paymentStatus)
        {
            var error = await _reservationService.UpdateStatusAsync(id, status, paymentStatus);
            if (error != null)
                TempData["Error"] = error;
            else
            {
                TempData["Success"] = _localizer["Rezervasyon durumu güncellendi."].Value;
                TempData["Highlight"] = id;
            }
            return RedirectToAction(nameof(ReservationList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelReservation(string id)
        {
            var error = await _reservationService.SetStatusAsync(id, ReservationStatuses.Cancelled);
            if (error != null)
                TempData["Error"] = error;
            else
            {
                TempData["Success"] = _localizer["Rezervasyon iptal edildi."].Value;
                TempData["Highlight"] = id;
            }
            return RedirectToAction(nameof(ReservationList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveNote(string id, string? note)
        {
            if (await _reservationService.SetNoteAsync(id, note))
            {
                TempData["Success"] = _localizer["Not kaydedildi."].Value;
                TempData["Highlight"] = id;
            }
            else
                TempData["Error"] = _localizer["Rezervasyon bulunamadı."].Value;
            return RedirectToAction(nameof(ReservationList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReservation(string id)
        {
            if (await _reservationService.DeleteReservationAsync(id))
                TempData["Success"] = _localizer["Rezervasyon silindi."].Value;
            else
                TempData["Error"] = _localizer["Rezervasyon bulunamadı."].Value;
            return RedirectToAction(nameof(ReservationList));
        }
    }
}