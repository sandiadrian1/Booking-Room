using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBookingSystem.DTO.Requests;
using RoomBookingSystem.Helpers;
using RoomBookingSystem.Services.Interfaces;

namespace RoomBookingSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 5;

            var (users, totalCount) = await _userService.GetPagedAsync(page, pageSize);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            return View(users);
        }


        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(UserRequest request)
        {
            if (!ModelState.IsValid) return View(request);

            var result = await _userService.CreateAsync(request);

            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                return View(request);
            }

            AlertHelper.Success(TempData, result.Message);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var data = await _userService.GetByIdAsync(id);

            if (data == null)
            {
                AlertHelper.Error(TempData, "Data Not Found");
                return RedirectToAction("Index");
            }

            var request = new UserRequest
            {
                UserId = data.UserId,
                Name = data.Name,
                Email = data.Email
            };

            return View(request);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(UserRequest request)
        {
            if (!ModelState.IsValid) return View(request);

            var result = await _userService.UpdateAsync(request);

            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                return View(request);
            }

            AlertHelper.Success(TempData, result.Message);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var result = await _userService.DeleteAsync(id);

            if (!result.Success)
                AlertHelper.Error(TempData, result.Message);
            else
                AlertHelper.Success(TempData, result.Message);

            return RedirectToAction("Index");
        }
    }
}
