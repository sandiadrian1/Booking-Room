using RoomBookingSystem.DTO.Requests;

namespace RoomBookingSystem.Services.Interfaces
{
    public interface IAuthService
    {
        Task<bool> AuthenticateAsync(HttpContext httpContext, LoginRequest loginRequest);
        Task<bool> RegisterAsync(RegisterRequest request);
        Task LogoutAsync(HttpContext httpContext);
    }
}
