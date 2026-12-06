using FarmerApi.IServices;
using AgriConnect.Shared.DTOs;

namespace FarmerApi.Services;

// The HttpClient is set up in Program.cs (address, service key and timeout).
// If SupplierApi is not running we return an empty list or null instead of crashing.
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

    public async Task<OrderResponseDto?> RegisterConfirmedOrderAsync(DeliveryOrderCreateDto dto)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/internal/orders", dto);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<OrderResponseDto>();
        }
        catch (Exception)
        {
            // the service is not running or did not answer in time
            return null;
        }
    }

    public async Task<List<OrderResponseDto>> GetDeliveryOrdersAsync(List<int> orderIds)
    {
        try
        {
            var filter = new OrderFilterDto { Ids = orderIds };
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
