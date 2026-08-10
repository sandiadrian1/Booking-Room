using RoomBookingSystem.Data;
using RoomBookingSystem.Services.Interfaces;
using RoomBookingSystem.Models;
using RoomBookingSystem.DTO.Responses;
using Microsoft.EntityFrameworkCore;
using RoomBookingSystem.DTO.Requests;

namespace RoomBookingSystem.Services
{
    public class RoomService : IRoomService
    {
        private readonly AppDbContext _context;

        public RoomService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<RoomResponse>> GetPagedAsync(int page, int pageSize)
        {
            var query = _context.Rooms.AsQueryable();

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new RoomResponse
                {
                    RoomId = r.RoomId,
                    RoomName = r.RoomName,
                    Capacity = r.Capacity,
                    Location = r.Location
                })
                .ToListAsync();

            return new PagedResult<RoomResponse>
            {
                Data = data,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };
        }
        public async Task<RoomResponse?> GetByIdAsync(int id)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null) 
                return null;

            return new RoomResponse
            {
                RoomId = room.RoomId,
                RoomName = room.RoomName,
                Capacity = room.Capacity,
                Location = room.Location
            };
        }

        public async Task<GlobalObjectResponse> AddAsync(RoomRequest request)
        {
            var exists = await _context.Rooms.AnyAsync(r => r.RoomName == request.RoomName && r.RoomId != request.RoomId);

            if (exists)
                return GlobalObjectResponse.Fail("Room already exists");

            var room = new Room
            {
                RoomName = request.RoomName,
                Capacity = request.Capacity,
                Location = request.Location,
                InsBy = request.InsBy,
                UpdBy = request.InsBy,
                UpdDt = DateTime.Now,
                InsDt = DateTime.Now,
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            return GlobalObjectResponse.Ok("Room created");
        }

        public async Task<GlobalObjectResponse> UpdateAsync(int id, RoomRequest request)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return GlobalObjectResponse.Fail("Room data not found.");

            room.RoomName = request.RoomName;
            room.Capacity = request.Capacity;
            room.Location = request.Location;
            room.UpdDt = DateTime.Now;
            room.UpdBy = request.UpdBy;

            await _context.SaveChangesAsync();

            return GlobalObjectResponse.Ok("Success Updated");
        }

        public async Task DeleteAsync(int id)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null) return;

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
        }
    }
}
