using Microsoft.EntityFrameworkCore;
using RoomBookingSystem.Data;
using RoomBookingSystem.Models;
using RoomBookingSystem.Services.Interfaces;

namespace RoomBookingSystem.Services
{
    public class MenuService : IMenuService
    {
        private readonly AppDbContext _context;
        public MenuService( AppDbContext dbContext) 
        { 
            _context = dbContext;
        }

        public async Task<List<Menu>> GetMenuByRoleAsync(string role)
        {
            return await _context.Menus
                .Where(m => m.Role == role)
                .ToListAsync();
        }
    }
}
