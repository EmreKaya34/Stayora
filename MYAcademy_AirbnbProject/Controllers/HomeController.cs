using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly IPublicService _publicService;

        public HomeController(IPublicService publicService)
        {
            _publicService = publicService;
        }

        public async Task<IActionResult> Index()
        {
            var value = await _publicService.GetHomeAsync();
            return View(value);
        }

        [Route("hata/{code:int:range(400,599)}")]
        [IgnoreAntiforgeryToken]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int code)
        {
            Response.StatusCode = code;
            return View("Error", code);
        }
    }
}
