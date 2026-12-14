using AgriConnect.Shared.DTOs;

namespace AdminApi.IServices;

// calls SupplierApi over HTTP
public interface ISupplierApiClient
{
    Task<List<QuotationResponseDto>> GetQuotationsForRequestsAsync(List<int> requestIds);
    Task<List<OrderResponseDto>> GetAllDeliveryOrdersAsync();
}
