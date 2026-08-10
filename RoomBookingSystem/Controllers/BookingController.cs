using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RoomBookingSystem.Data;
using RoomBookingSystem.DTO.Requests;
using RoomBookingSystem.DTO.Responses;
using RoomBookingSystem.Helpers;
using RoomBookingSystem.Models;
using RoomBookingSystem.Services;
using RoomBookingSystem.Services.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RoomBookingSystem.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly IUserService _userService;
        private readonly AppDbContext _context;

        public BookingController(IBookingService bookingService,IUserService userService, AppDbContext context)
        {
            _bookingService = bookingService;
            _userService = userService;
            _context = context;
        }
        public async Task<IActionResult> Index(int page = 1, DateTime? date = null, int? roomId = null)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);
            int pageSize = 5;

            if (User.IsInRole("Admin"))
            {
                var data = await _bookingService.GetFilteredAsync(page, pageSize, date, roomId);

                var rooms = await _context.Rooms.ToListAsync();
                ViewBag.Rooms = new SelectList(rooms, "RoomId", "RoomName", roomId);

                ViewBag.SelectedDate = date;

                return View(data);
            }

            var result = await _bookingService.GetByUserPaged(userId, page, pageSize);
            return View("BookingUser", result);

        }
        public async Task<IActionResult> Details(int id)
        {
            var data = await _bookingService.GetByIdAsync(id);
            if (data == null)
            {
                AlertHelper.Error(TempData, "Data Not Found!");
                return RedirectToAction(nameof(Index));
            }

            return View(data);
        }

        public async Task<IActionResult> Create()
        {
            var rooms = await _bookingService.GetRoomsAsync();
            ViewBag.Rooms = new SelectList(rooms, "Id", "Name");

            if (User.IsInRole("Admin"))
            {
                var users = await _userService.GetAllAsync();
                ViewBag.Users = new SelectList(users, "UserId", "Name");
            }

            return View(new BookingRequest());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingRequest request)
        {
            if (!ModelState.IsValid)
            {
                if (User.IsInRole("Admin"))
                {
                    var users = await _userService.GetAllAsync();
                    ViewBag.Users = new SelectList(users, "UserId", "Name");
                }

                return View(request);
            }

            if (!User.IsInRole("Admin"))
            {
                var userId = int.Parse(User.FindFirst("UserId").Value);
                request.UserId = userId;
            }

            var result = await _bookingService.AddAsync(request);

            if (!result.Success)
            {
                var rooms = await _bookingService.GetRoomsAsync();

                ViewBag.Rooms = new SelectList(rooms, "Id", "Name");

                if (User.IsInRole("Admin"))
                {
                    var users = await _userService.GetAllAsync();
                    ViewBag.Users = new SelectList(users, "UserId", "Name");
                }

                ModelState.AddModelError("", result.Message);
                return View(request);
            }

            AlertHelper.Success(TempData, result.Message);
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Edit(int id)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);

            var data = await _bookingService.GetByIdAsync(id);

            if (data == null)
            {
                AlertHelper.Error(TempData, "Data Not Found!");
                return RedirectToAction(nameof(Index));
            }

            if (data.UserId != userId && !User.IsInRole("Admin"))
            {;
                AlertHelper.Error(TempData, "Unauthorized!");
                return RedirectToAction(nameof(Index));
            }

            if (data.BookingDate < DateTime.Today)
            {
                AlertHelper.Error(TempData, "The booking period has passed; it cannot be changed.");
                return RedirectToAction(nameof(Index));
            }

            if (data.Status == BookingStatus.Approved)
            {
                AlertHelper.Error(TempData, "The booking has been approved and cannot be changed!");
                return RedirectToAction(nameof(Index));
            }

            var rooms = await _bookingService.GetRoomsAsync();

            ViewBag.Rooms = new SelectList(rooms, "Id", "Name");

            return View(new BookingRequest
            {
                RoomId = data.RoomId,
                UserId = data.UserId,
                BookingDate = data.BookingDate,
                Description = data.Description
            });
        }


        [HttpPost]
        public async Task<IActionResult> Edit(int id, BookingRequest request)
        {
            if (!ModelState.IsValid)
            {
                var rooms = await _bookingService.GetRoomsAsync();
                ViewBag.Rooms = new SelectList(rooms, "Id", "Name");

                return View(request);
            }
            var existing = await _bookingService.GetByIdAsync(id);

            if (existing.Status == BookingStatus.Approved)
            {
                AlertHelper.Error(TempData, "The booking has been approved and cannot be changed!");
                return RedirectToAction(nameof(Index));
            }

            var result = await _bookingService.UpdateAsync(id, request);

            if (!result.Success)
            {
                var rooms = await _bookingService.GetRoomsAsync();
                ViewBag.Rooms = new SelectList(rooms, "Id", "Name");

                ModelState.AddModelError("", result.Message);
                return View(request);
            }

            AlertHelper.Success(TempData, result.Message);
            return RedirectToAction(nameof(Index));
        }


        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _bookingService.GetByIdAsync(id);

            if (booking.Status == BookingStatus.Approved)
            {
                AlertHelper.Error(TempData, "The booking has been approved and cannot be changed!!");
                return RedirectToAction(nameof(Index));
            }

            await _bookingService.DeleteAsync(id);
          
            AlertHelper.Success(TempData, "Booking successfully cancelled");
            return RedirectToAction(nameof(Index));
        }


        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Approve(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                AlertHelper.Error(TempData, "Data Not Found!");
                return RedirectToAction(nameof(Index));
            }

            booking.Status = BookingStatus.Approved;
            await _context.SaveChangesAsync();

            AlertHelper.Success(TempData, "Booking approved!");
            
            return RedirectToAction("Index", "Home");
        }


        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reject(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            booking.Status = BookingStatus.Rejected;
            await _context.SaveChangesAsync();

            AlertHelper.Success(TempData, "Booking rejected!");
            return RedirectToAction("Index", "Home");
        }
    }
}
