using RoomBookingSystem.Models;

namespace RoomBookingSystem.Services.Interfaces
{
    public interface IMenuService
    {
        Task<List<Menu>> GetMenuByRoleAsync(string role);
    }
}
