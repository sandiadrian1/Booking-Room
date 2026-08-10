using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBookingSystem.Data;
using RoomBookingSystem.DTO.Requests;
using RoomBookingSystem.Helpers;
using RoomBookingSystem.Services.Interfaces;

namespace RoomBookingSystem.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginRequest model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var success = await _authService.AuthenticateAsync(HttpContext, model);

            if (!success)
            {
                ModelState.AddModelError("", "Username atau Password salah");
                return View(model);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterRequest model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var success = await _authService.RegisterAsync(model);
            if (!success)
            {
                AlertHelper.Error(TempData, "Username already used!");
                return View(model);
            }

            TempData["Success"] = "Registration successful. Please log in.";
            return RedirectToAction("Login");
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync(HttpContext);
            return RedirectToAction("Login");
        }
    }
}
