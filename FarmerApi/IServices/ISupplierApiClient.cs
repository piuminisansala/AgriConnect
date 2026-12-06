using AgriConnect.Shared.DTOs;

namespace FarmerApi.IServices;

// calls SupplierApi over HTTP
public interface ISupplierApiClient
{
    Task<List<QuotationResponseDto>> GetQuotationsForRequestsAsync(List<int> requestIds);
    Task<OrderResponseDto?> RegisterConfirmedOrderAsync(DeliveryOrderCreateDto dto);
    Task<List<OrderResponseDto>> GetDeliveryOrdersAsync(List<int> orderIds);
}
