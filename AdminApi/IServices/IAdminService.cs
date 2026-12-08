using AdminApi.DTOs;
using AgriConnect.Shared.DTOs;

namespace AdminApi.IServices;

public interface IAdminService
{
    Task<List<UserResponseDto>> GetAllUsersAsync();
    Task<UserResponseDto?> CreateUserAsync(CreateUserDto dto);
    Task<UserResponseDto?> UpdateUserStatusAsync(string role, int userId, UpdateUserStatusDto dto, int adminId);
    Task<List<OrderResponseDto>> GetAllOrdersAsync();
    Task<List<SupplyRequestResponseDto>> GetAllRequestsAsync();
    Task<AnalyticsDto> GetAnalyticsAsync();
}
