using OfficerApi.IServices;
using AgriConnect.Shared.DTOs;

namespace OfficerApi.Services;

// The HttpClient is set up in Program.cs (address, service key and timeout).
// If SupplierApi is not running we return an empty list or false instead of crashing.
public class SupplierApiClient : ISupplierApiClient
{
    private readonly HttpClient _httpClient;

    public SupplierApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<QuotationResponseDto>> GetQuotationsForRequestsAsync(List<int> requestIds)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/internal/quotations/search", requestIds);

            if (!response.IsSuccessStatusCode)
                return new List<QuotationResponseDto>();

            var quotations = await response.Content.ReadFromJsonAsync<List<QuotationResponseDto>>();
            return quotations ?? new List<QuotationResponseDto>();
        }
        catch (Exception)
        {
            // the service is not running or did not answer in time
            return new List<QuotationResponseDto>();
        }
    }

    public async Task<bool> ReviewQuotationsAsync(int requestId, List<int> approvedIds)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync($"api/internal/requests/{requestId}/review-quotations", approvedIds);
            return response.IsSuccessStatusCode;
        }
        catch (Exception)
        {
            // the service is not running or did not answer in time
            return false;
        }
    }
}
