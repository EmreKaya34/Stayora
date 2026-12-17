using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutSideBarComponentPartial : ViewComponent
    {
        private readonly IReservationService _reservationService;

        public _AdminLayoutSideBarComponentPartial(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var counts = await _reservationService.GetStatusCountsAsync();
            ViewBag.CancelledCount = counts[ReservationStatuses.Cancelled];
            return View();
        }
    }
}
