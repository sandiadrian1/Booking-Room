using RoomBookingSystem.DTO.Requests;
using RoomBookingSystem.DTO.Responses;

namespace RoomBookingSystem.Services.Interfaces
{
    public interface IBookingService
    {
        Task<PagedResult<BookingResponse>> GetAllAsync(int pageNumber, int pageSize);
        Task<PagedResult<BookingResponse>> GetByUserPaged(int userId, int page, int pageSize);
        Task<PagedResult<BookingResponse>> GetFilteredAsync(int page, int pageSize, DateTime? date, int? roomId);
        Task<BookingResponse?> GetByIdAsync(int id);
        Task<List<GetDataRoom>> GetRoomsAsync();
        Task<List<BookingResponse>> GetByUserIdAsync(int userId);
        Task<GlobalObjectResponse> AddAsync(BookingRequest request);
        Task<GlobalObjectResponse> UpdateAsync(int id, BookingRequest request);
        Task DeleteAsync(int id);
    }
}
