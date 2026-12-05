using AgriConnect.Shared.DTOs;

namespace AdminApi.IServices;

// manages the user accounts that live in FarmerApi, SupplierApi and OfficerApi
// role = "Farmer", "Supplier" or "Officer"
public interface IUserApiClient
{
    Task<List<UserResponseDto>> GetUsersAsync(string role);
    Task<UserResponseDto?> CreateUserAsync(string role, RegisterDto dto);
    Task<UserResponseDto?> UpdateUserStatusAsync(string role, int userId, UpdateUserStatusDto dto);
}
