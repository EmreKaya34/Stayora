using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MYAcademy_AirbnbProject.Dtos.AdminDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [AllowAnonymous]
    public class AuthController : Controller
    {
        private readonly IAdminAuthService _adminAuthService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public AuthController(IAdminAuthService adminAuthService, IStringLocalizer<SharedResource> localizer)
        {
            _adminAuthService = adminAuthService;
            _localizer = localizer;
        }

        private IActionResult RedirectAfterLogin(string? returnUrl)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectAfterLogin(returnUrl);

            return View(new LoginAdminDto { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginAdminDto loginAdminDto)
        {
            if (!ModelState.IsValid)
                return View(loginAdminDto);

            var (admin, error) = await _adminAuthService.LoginAsync(loginAdminDto.Username, loginAdminDto.Password);
            if (admin == null)
            {
                ModelState.AddModelError(string.Empty, error ?? _localizer["Giriş yapılamadı."]);
                loginAdminDto.Password = string.Empty;
                return View(loginAdminDto);
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, admin.AdminId),
                new(ClaimTypes.Name, admin.FullName ?? admin.Username),
                new("Username", admin.Username),
                new(ClaimTypes.Email, admin.Email ?? ""),
                new(ClaimTypes.Role, "Admin")
            };
            var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties
            {
                IsPersistent = loginAdminDto.RememberMe,
                ExpiresUtc = loginAdminDto.RememberMe ? DateTimeOffset.UtcNow.AddDays(7) : null
            });

            return RedirectAfterLogin(loginAdminDto.ReturnUrl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Success"] = _localizer["Oturum kapatıldı."].Value;
            return RedirectToAction(nameof(Login));
        }
    }
}
