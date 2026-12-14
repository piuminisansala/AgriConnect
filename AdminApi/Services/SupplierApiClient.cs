using AdminApi.IServices;
using AgriConnect.Shared.DTOs;

namespace AdminApi.Services;

// The HttpClient is set up in Program.cs (address, service key and timeout).
// If SupplierApi is not running we return empty data instead of crashing.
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

    public async Task<List<OrderResponseDto>> GetAllDeliveryOrdersAsync()
    {
        try
        {
            // no ids = every order
            var filter = new OrderFilterDto();
            var response = await _httpClient.PostAsJsonAsync("api/internal/orders/search", filter);

            if (!response.IsSuccessStatusCode)
                return new List<OrderResponseDto>();

            var orders = await response.Content.ReadFromJsonAsync<List<OrderResponseDto>>();
            return orders ?? new List<OrderResponseDto>();
        }
        catch (Exception)
        {
            // the service is not running or did not answer in time
            return new List<OrderResponseDto>();
        }
    }
}
