using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoomBookingSystem.Data;
using RoomBookingSystem.DTO.Requests;
using RoomBookingSystem.Helpers;
using RoomBookingSystem.Services.Interfaces;

namespace RoomBookingSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoomController : Controller
    {
        private readonly IRoomService _roomService;

        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 5;
            var roomResponses = await _roomService.GetPagedAsync(page,pageSize);

            int totalPages = (int)Math.Ceiling((double)roomResponses.TotalCount / pageSize);

            if (page > totalPages && totalPages > 0)
            {
                page = totalPages;
                roomResponses = await _roomService.GetPagedAsync(page, pageSize);
            }
            return View(roomResponses);
        }

        public async Task<IActionResult> Details(int id)
        {
            var roomResponses = await _roomService.GetByIdAsync(id);

            if (roomResponses == null) 
                return NotFound();

            return View(roomResponses);
        }

        public IActionResult Create()
        {
            return View(new RoomRequest());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RoomRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            request.InsBy = User.Identity.Name;

            var result = await _roomService.AddAsync(request);

            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                return View(request);
            }

            AlertHelper.Success(TempData, result.Message);
            return RedirectToAction(nameof(Index));  
        }

        public async Task<IActionResult> Edit(int id)
        {
            var roomResponse = await _roomService.GetByIdAsync(id);

            if (roomResponse == null)
            {
                AlertHelper.Error(TempData, "Data Not Found!");
                return RedirectToAction(nameof(Index));
            }

            return View(new RoomRequest
            {
                RoomId = id,
                RoomName = roomResponse.RoomName,
                Capacity = roomResponse.Capacity,
                Location = roomResponse.Location
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RoomRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            request.UpdBy = User.Identity.Name;

            var result = await _roomService.UpdateAsync(id, request);

            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                return View(request);
            }

            AlertHelper.Success(TempData, result.Message);
            return RedirectToAction(nameof(Index));
        }

       
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _roomService.DeleteAsync(id);

            AlertHelper.Success(TempData, "Room Succesfully Cancelled.");
            return RedirectToAction(nameof(Index));
        }

    }
}
