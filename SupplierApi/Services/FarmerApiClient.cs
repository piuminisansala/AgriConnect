using SupplierApi.IServices;
using AgriConnect.Shared.DTOs;
namespace SupplierApi.Services;

// The HttpClient is set up in Program.cs (address, service key and timeout).
// If FarmerApi is not running we return an empty list or null instead of crashing.
public class FarmerApiClient : IFarmerApiClient
{
    private readonly HttpClient _httpClient;
    public FarmerApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    public async Task<SupplyRequestResponseDto?> GetSupplyRequestAsync(int requestId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/internal/requests/{requestId}");
            if (!response.IsSuccessStatusCode)
                return null;
            return await response.Content.ReadFromJsonAsync<SupplyRequestResponseDto>();
        }
        catch (Exception)
        {
            // the service is not running or did not answer in time
            return null;
        }
    }
    public async Task<List<SupplyRequestResponseDto>> GetSupplyRequestsAsync(string status)
    {
        try
        {
            var filter = new RequestFilterDto { Status = status };
            var response = await _httpClient.PostAsJsonAsync("api/internal/requests/search", filter);
            if (!response.IsSuccessStatusCode)
                return new List<SupplyRequestResponseDto>();
            var requests = await response.Content.ReadFromJsonAsync<List<SupplyRequestResponseDto>>();
            return requests ?? new List<SupplyRequestResponseDto>();
        }
        catch (Exception)
        {
            // the service is not running or did not answer in time
            return new List<SupplyRequestResponseDto>();
        }
    }
}