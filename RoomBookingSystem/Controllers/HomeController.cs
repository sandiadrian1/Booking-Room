using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RoomBookingSystem.Data;
using RoomBookingSystem.Models;
using RoomBookingSystem.Services.Interfaces;

namespace RoomBookingSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IBookingService _bookingService;
        private readonly AppDbContext _appDbContext;

        public HomeController(ILogger<HomeController> logger, IBookingService bookingService, AppDbContext appDbContext)   
        {
            _logger = logger;
            _bookingService = bookingService;
            _appDbContext = appDbContext;
        }

        public async Task<IActionResult> Index(int page = 1, DateTime? date = null, int? roomId = null)
        {
            if (User.IsInRole("Admin"))
            {
                int pageSize = 5;

                var bookings = await _bookingService.GetFilteredAsync(page, pageSize, date, roomId);

                var totalRooms = await _appDbContext.Rooms.CountAsync();
                var totalBookings = await _appDbContext.Bookings.CountAsync();

                var rooms = await _appDbContext.Rooms.ToListAsync();
                ViewBag.Rooms = new SelectList(rooms, "RoomId", "RoomName", roomId);

                ViewBag.SelectedDate = date;
                ViewBag.TotalRooms = totalRooms;
                ViewBag.TotalBookings = totalBookings;

                return View("AdminDashboard", bookings);
            }

            var userId = int.Parse(User.FindFirst("UserId").Value);
            var userBookings = await _bookingService.GetByUserIdAsync(userId);

            return View("UserDashboard", userBookings);
        }
    }
}
