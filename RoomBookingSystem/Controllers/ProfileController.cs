using Microsoft.AspNetCore.Mvc;
using RoomBookingSystem.DTO.Requests;
using RoomBookingSystem.Services.Interfaces;

public class ProfileController : Controller
{
    private readonly IUserService _userService;

    public ProfileController(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = int.Parse(User.FindFirst("UserId").Value);

        var data = await _userService.GetByIdAsync(userId);

        return View(data);
    }

    public async Task<IActionResult> Edit()
    {
        var userId = int.Parse(User.FindFirst("UserId").Value);

        var data = await _userService.GetByIdAsync(userId);

        return View(new UserRequest
        {
            UserId = data.UserId,
            Name = data.Name,
            Email = data.Email
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(UserRequest request)
    {
        var result = await _userService.UpdateAsync(request);

        if (!result.Success)
        {
            ModelState.AddModelError("", result.Message);
            return View(request);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction("Index");
    }
}