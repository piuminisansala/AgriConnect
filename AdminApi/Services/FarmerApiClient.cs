using AdminApi.DTOs;
using AdminApi.IServices;
using AgriConnect.Shared.DTOs;

namespace AdminApi.Services;

// The HttpClient is set up in Program.cs (address, service key and timeout).
// If FarmerApi is not running we return empty data instead of crashing.
public class FarmerApiClient : IFarmerApiClient
{
    private readonly HttpClient _httpClient;

    public FarmerApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<SupplyRequestResponseDto>> GetAllSupplyRequestsAsync()
    {
        try
        {
            // an empty filter returns every request
            var filter = new RequestFilterDto();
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

    // the public marketplace list (only crops that are still available)
    public async Task<List<CropListingResponseDto>> GetAvailableCropListingsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/marketplace/crops");

            if (!response.IsSuccessStatusCode)
                return new List<CropListingResponseDto>();

            var crops = await response.Content.ReadFromJsonAsync<List<CropListingResponseDto>>();
            return crops ?? new List<CropListingResponseDto>();
        }
        catch (Exception)
        {
            // the service is not running or did not answer in time
            return new List<CropListingResponseDto>();
        }
    }
}
