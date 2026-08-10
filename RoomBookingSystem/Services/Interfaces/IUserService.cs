using RoomBookingSystem.DTO.Requests;
using RoomBookingSystem.DTO.Responses;

namespace RoomBookingSystem.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserResponse>> GetAllAsync();
        Task<(List<UserResponse>, int totalCount)> GetPagedAsync(int page, int pageSize);
        Task<UserResponse> GetByIdAsync(int id);
        Task<GlobalObjectResponse> CreateAsync(UserRequest request);
        Task<GlobalObjectResponse> UpdateAsync(UserRequest request);
        Task<GlobalObjectResponse> DeleteAsync(int id);
    }
}
