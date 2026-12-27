using System.Security.Claims;
using DentalWeb.Models;
using DentalWeb.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApiClient _api;
        public AccountController(ApiClient api) => _api = api;

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginVm());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVm vm, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(vm);

            var r = await _api.Post<LoginResult>("api/auth/login", new { vm.Username, vm.Password });
            if (!r.Ok)
            {
                ModelState.AddModelError("", r.Message!);
                return View(vm);
            }

            var d = r.Data!;
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, d.FullName),
                new(ClaimTypes.Role, d.Role),
                new("uid", d.UserId.ToString()),
                new("token", d.Token)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(new ClaimsPrincipal(identity));

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);

            return d.Role switch
            {
                "Admin" => RedirectToAction("Index", "Admin"),
                "Doctor" => RedirectToAction("Index", "Doctor"),
                _ => RedirectToAction("MyAppointments", "Patient")
            };
        }

        [HttpGet]
        public IActionResult Register() => View(new RegisterVm());

        [HttpPost]
        public async Task<IActionResult> Register(RegisterVm vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var r = await _api.Post<object>("api/auth/register",
                new { vm.FullName, vm.Username, vm.Password, vm.Phone, vm.Email });
            if (!r.Ok)
            {
                ModelState.AddModelError("", r.Message!);
                return View(vm);
            }
            TempData["Success"] = "Account toiri hoyeche. Ekhon login koro.";
            return RedirectToAction(nameof(Login));
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [Authorize, HttpGet]
        public IActionResult ChangePassword() => View(new ChangePasswordVm());

        [Authorize, HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordVm vm)
        {
            if (!ModelState.IsValid) return View(vm);
            var r = await _api.Post<object>("api/auth/change-password",
                new { vm.OldPassword, vm.NewPassword });
            if (!r.Ok)
            {
                ModelState.AddModelError("", r.Message!);
                return View(vm);
            }
            TempData["Success"] = "Password change hoyeche";
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied() => View();
    }
}