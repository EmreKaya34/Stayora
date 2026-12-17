using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.ViewComponents.ReviewViewComponent
{
    public class _ReviewStatisticsComponentPartial : ViewComponent
    {
        private readonly IReviewService _reviewService;

        public _ReviewStatisticsComponentPartial(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            ViewBag.TotalReviewCount = await _reviewService.GetTotalReviewCountAsync();
            ViewBag.AverageRating = await _reviewService.GetAverageRatingAsync();
            ViewBag.Last30DaysReview = await _reviewService.GetLast30DaysReviewCountAsync();
            ViewBag.PublishedReviewCount = await _reviewService.GetPublishedReviewCountAsync();

            var reviews = await _reviewService.GetAllReviewsAsync();
            var approved = reviews.Where(x => ReviewStatuses.Normalize(x.Status) == ReviewStatuses.Approved).ToList();
            var positive = approved.Count(x => x.Rating >= 4);

            ViewBag.HiddenCount = reviews.Count(x => ReviewStatuses.Normalize(x.Status) == ReviewStatuses.Hidden);
            ViewBag.PendingCount = reviews.Count(x => ReviewStatuses.Normalize(x.Status) == ReviewStatuses.Pending);
            ViewBag.PositiveCount = positive;
            ViewBag.PositiveRate = approved.Any() ? (int)Math.Round(100.0 * positive / approved.Count) : 0;

            return View();
        }
    }
}