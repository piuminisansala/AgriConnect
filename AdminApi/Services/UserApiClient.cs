using AdminApi.IServices;
using AgriConnect.Shared.DTOs;

namespace AdminApi.Services;

// Each role has its own API, e.g. Farmer -> Services:FarmerApi in appsettings.json.
// The service key and timeout are set in Program.cs.
public class UserApiClient : IUserApiClient
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;

    public UserApiClient(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _config = config;
    }

    public async Task<List<UserResponseDto>> GetUsersAsync(string role)
    {
        try
        {
            var response = await _httpClient.GetAsync(GetServiceUrl(role) + "/api/internal/users");

            if (!response.IsSuccessStatusCode)
                return new List<UserResponseDto>();

            var users = await response.Content.ReadFromJsonAsync<List<UserResponseDto>>();
            return users ?? new List<UserResponseDto>();
        }
        catch (Exception)
        {
            // the service is not running or did not answer in time
            return new List<UserResponseDto>();
        }
    }

    public async Task<UserResponseDto?> CreateUserAsync(string role, RegisterDto dto)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(GetServiceUrl(role) + "/api/internal/users", dto);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<UserResponseDto>();
        }
        catch (Exception)
        {
            // the service is not running or did not answer in time
            return null;
        }
    }

    public async Task<UserResponseDto?> UpdateUserStatusAsync(string role, int userId, UpdateUserStatusDto dto)
    {
        try
        {
            var url = GetServiceUrl(role) + "/api/internal/users/" + userId + "/status";
            var response = await _httpClient.PatchAsJsonAsync(url, dto);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<UserResponseDto>();
        }
        catch (Exception)
        {
            // the service is not running or did not answer in time
            return null;
        }
    }

    // e.g. "Farmer" -> http://localhost:5001
    private string GetServiceUrl(string role)
    {
        return _config["Services:" + role + "Api"]!;
    }
}
