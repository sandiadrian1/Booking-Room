using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using RoomBookingSystem.Data;
using RoomBookingSystem.Services.Interfaces;
using RoomBookingSystem.DTO.Requests;
using RoomBookingSystem.Models;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;

    public AuthService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> AuthenticateAsync(HttpContext httpContext, LoginRequest loginRequest)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == loginRequest.Username);

        if (user == null)
            return false;

        var isValid = BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.Passwd);

        if (!isValid)
            return false;

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("UserId", user.UserId.ToString())
        };

        var identity = new ClaimsIdentity(claims, "Cookies");
        var principal = new ClaimsPrincipal(identity);

        await httpContext.SignInAsync("Cookies", principal);

        return true;
    }

    public async Task<bool> RegisterAsync(RegisterRequest request)
    { 
        var exists = await _context.Users.AnyAsync(u => u.UserName.ToLower() == request.Username.ToLower());
        if (exists) return false;

        var user = new User
        {
            UserName = request.Username,
            Passwd = BCrypt.Net.BCrypt.HashPassword(request.Password),
            InsDt = DateTime.Now,
            Email = request.Email,
            Role = "User"
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return true;
    }


    public async Task LogoutAsync(HttpContext httpContext)
    {
        await httpContext.SignOutAsync("Cookies");
    }
}