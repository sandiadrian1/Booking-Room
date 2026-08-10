using RoomBookingSystem.DTO.Requests;
using RoomBookingSystem.DTO.Responses;

namespace RoomBookingSystem.Services.Interfaces
{
    public interface IRoomService
    {
        Task<PagedResult<RoomResponse>> GetPagedAsync(int page, int pageSize);
        Task<RoomResponse> GetByIdAsync(int id);
        Task<GlobalObjectResponse> AddAsync(RoomRequest request);
        Task<GlobalObjectResponse> UpdateAsync(int id, RoomRequest request);
        Task DeleteAsync(int id);
    }
}
