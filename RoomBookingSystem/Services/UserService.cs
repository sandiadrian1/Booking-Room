using Microsoft.EntityFrameworkCore;
using RoomBookingSystem.Data;
using RoomBookingSystem.DTO.Requests;
using RoomBookingSystem.DTO.Responses;
using RoomBookingSystem.Models;
using RoomBookingSystem.Services.Interfaces;

namespace RoomBookingSystem.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserResponse>> GetAllAsync()
        {
            return await _context.Users
                .Select(x => new UserResponse
                {
                    UserId = x.UserId,
                    Name = x.UserName,
                    Email = x.Email
                }).ToListAsync();
        }

        public async Task<(List<UserResponse>, int totalCount)> GetPagedAsync(int page, int pageSize)
        {
            var query = _context.Users
                .Where(x => x.Role != "Admin")
                .Select(x => new UserResponse
            {
                UserId = x.UserId,
                Name = x.UserName,
                Email = x.Email
            });

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderBy(x => x.UserId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (data, totalCount);
        }

        public async Task<UserResponse?> GetByIdAsync(int id)
        {
            return await _context.Users
                .Where(x => x.UserId == id)
                .Select(x => new UserResponse
                {
                    UserId = x.UserId,
                    Name = x.UserName,
                    Email = x.Email
                }).FirstOrDefaultAsync();
        }

        public async Task<GlobalObjectResponse> CreateAsync(UserRequest request)
        {
            var exist = await _context.Users
                .AnyAsync(x => x.Email == request.Email);

            if (exist)
                return GlobalObjectResponse.Fail("Email is already in use.");

            var user = new User
            {
                UserName = request.Name,
                Email = request.Email
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return GlobalObjectResponse.Ok("User success created!");
        }

        public async Task<GlobalObjectResponse> UpdateAsync(UserRequest request)
        {
            var user = await _context.Users.FindAsync(request.UserId);
            if (user == null)
                return GlobalObjectResponse.Fail("User not Found");

            var emailExist = await _context.Users
                .AnyAsync(x => x.Email == request.Email && x.UserId != request.UserId);

            if (emailExist)
                return GlobalObjectResponse.Fail("Email is already in use.");

            user.UserName = request.Name;
            user.Email = request.Email;

            await _context.SaveChangesAsync();

            return GlobalObjectResponse.Ok("User Updated");
        }

        public async Task<GlobalObjectResponse> DeleteAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return GlobalObjectResponse.Fail("Data User Not Found");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return GlobalObjectResponse.Ok("User successfully deleted");
        }
    }
}
