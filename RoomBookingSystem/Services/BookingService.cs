using Microsoft.EntityFrameworkCore;
using RoomBookingSystem.Data;
using RoomBookingSystem.DTO.Requests;
using RoomBookingSystem.DTO.Responses;
using RoomBookingSystem.Models;
using RoomBookingSystem.Services.Interfaces;
using static RoomBookingSystem.Controllers.BookingController;

namespace RoomBookingSystem.Services
{
    public class BookingService : IBookingService
    {
        private readonly AppDbContext _context;

        public BookingService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<BookingResponse>> GetFilteredAsync(
          int page, int pageSize, DateTime? date, int? roomId)
        {
            var query = _context.Bookings
                .Include(b => b.Room)
                .Include(b => b.User)
                .AsQueryable();

            if (date.HasValue)
                query = query.Where(x => x.BookingDate.Date == date.Value.Date);

            if (roomId.HasValue)
                query = query.Where(x => x.RoomId == roomId);

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.BookingDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new BookingResponse
                {
                    BookingId = x.BookingId,
                    RoomName = x.Room.RoomName,
                    UserName = x.User.UserName,
                    BookingDate = x.BookingDate,
                    Description = x.Description,
                    Status = x.Status,
                })
                .ToListAsync();

            return new PagedResult<BookingResponse>
            {
                Data = data,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };
        }
        public async Task<PagedResult<BookingResponse>> GetAllAsync(int pageNumber, int pageSize)
        {
            var query = _context.Bookings
                .Include(b => b.Room)
                .Include(b => b.User);

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderByDescending(b => b.BookingDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BookingResponse
                {
                    BookingId = b.BookingId,
                    RoomName = b.Room.RoomName,
                    UserName = b.User.UserName,
                    BookingDate = b.BookingDate,
                    Description = b.Description,
                    Status = b.Status
                })
                .ToListAsync();

            return new PagedResult<BookingResponse>
            {
                Data = data,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
        public async Task<BookingResponse?> GetByIdAsync(int id)
        {
            var b = await _context.Bookings
                .Include(x => x.Room)
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.BookingId == id);

            if (b == null) 
                return null;

            return new BookingResponse
            {
                BookingId = b.BookingId,
                RoomId = b.RoomId,
                RoomName = b.Room.RoomName,
                UserId = b.UserId,
                UserName = b.User.UserName,
                BookingDate = b.BookingDate,
                Description = b.Description,
                Status = b.Status
            };
        }

        public async Task<PagedResult<BookingResponse>> GetByUserPaged(int userId, int page, int pageSize)
        {
            var query = _context.Bookings
                .Where(x => x.UserId == userId)
                .Include(x => x.Room)
                .Include(x => x.User);

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.BookingDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new BookingResponse
                {
                    BookingId = x.BookingId,
                    RoomName = x.Room.RoomName,
                    UserName = x.User.UserName,
                    BookingDate = x.BookingDate,
                    Description = x.Description,
                    Status = x.Status
                })
                .ToListAsync();

            return new PagedResult<BookingResponse>
            {
                Data = data,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };
        }
        public async Task<List<GetDataRoom>> GetRoomsAsync()
        {
            return await _context.Rooms
                .Select(r => new GetDataRoom
                {
                    Id = r.RoomId,
                    Name = r.RoomName
                }).ToListAsync();
        }

        public async Task<List<BookingResponse>> GetByUserIdAsync(int userId)
        {
            return await _context.Bookings
                .Where(b => b.UserId == userId)
                .Include(b => b.Room)
                .Include(b => b.User)
                .Select(b => new BookingResponse
                {
                    BookingId = b.BookingId,
                    RoomName = b.Room.RoomName,
                    UserName = b.User.UserName,
                    BookingDate = b.BookingDate,
                    Description = b.Description,
                    Status = b.Status
                }).ToListAsync();
        }

        public async Task<GlobalObjectResponse> AddAsync(BookingRequest request)
        {
            var roomExists = await _context.Bookings.AnyAsync(b =>
                b.RoomId == request.RoomId &&
                b.BookingDate.Date == request.BookingDate.Date
            );

            if (roomExists)
                return GlobalObjectResponse.Fail("Room already booked on this date");

            var userExists = await _context.Bookings.AnyAsync(b =>
                b.UserId == request.UserId &&
                b.BookingDate.Date == request.BookingDate.Date);

            if (userExists)
                return GlobalObjectResponse.Fail("You already have a booking on this date");

            var booking = new Booking
            {
                RoomId = request.RoomId,
                UserId = request.UserId,
                BookingDate = request.BookingDate,
                Description = request.Description,
                InsDt = DateTime.Now,
            };
                booking.Status = BookingStatus.Pending;

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return GlobalObjectResponse.Ok("Booking created");
        }

        public async Task<GlobalObjectResponse> UpdateAsync(int id, BookingRequest request)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null) 
                return GlobalObjectResponse.Fail("Not Found");

            var exists = await _context.Bookings.AnyAsync(b =>
                b.RoomId == request.RoomId &&
                b.BookingDate.Date == request.BookingDate.Date &&
                b.BookingId != id
            );

            if (exists)
                return GlobalObjectResponse.Fail("Room already booked on this date");

            //var userExists = await _context.Bookings.AnyAsync(b =>
            //    b.UserId == request.UserId &&
            //    b.BookingDate.Date == request.BookingDate.Date &&
            //    b.BookingId != request.BookingId);


            //if (userExists)
            //    return GlobalObjectResponse.Fail("You already have a booking on this date");

            booking.RoomId = request.RoomId;
            booking.UserId = request.UserId;
            booking.BookingDate = request.BookingDate;
            booking.Description = request.Description;

            await _context.SaveChangesAsync();

            return GlobalObjectResponse.Ok("Updated");
        }

        public async Task DeleteAsync(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return;

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
        }
    }
}
