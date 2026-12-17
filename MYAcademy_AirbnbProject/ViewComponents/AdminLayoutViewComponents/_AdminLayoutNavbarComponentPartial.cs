using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutNavbarComponentPartial : ViewComponent
    {
        private readonly IReservationService _reservationService;

        public _AdminLayoutNavbarComponentPartial(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var counts = await _reservationService.GetStatusCountsAsync();
            ViewBag.PendingCount = counts[ReservationStatuses.Pending];
            return View();
        }
    }
}
