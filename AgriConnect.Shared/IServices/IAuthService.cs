using AgriConnect.Shared.DTOs;

namespace AgriConnect.Shared.IServices;

public interface IAuthService
{
    // only FarmerApi and SupplierApi let people register themselves
    Task<AuthResponseDto?> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
    // used by AdminApi to manage the accounts in each service
    Task<List<UserResponseDto>> GetAllUsersAsync();
    Task<UserResponseDto?> CreateUserAsync(RegisterDto dto);
    Task<UserResponseDto?> UpdateUserStatusAsync(int userId, UpdateUserStatusDto dto);
}
