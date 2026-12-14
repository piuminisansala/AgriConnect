using SupplierApi.DTOs;
using AgriConnect.Shared.DTOs;

namespace SupplierApi.IServices;

public interface ISupplierService
{
    // used by the supplier
    Task<List<InventoryItemResponseDto>> GetInventoryAsync(int supplierId);
    Task<InventoryItemResponseDto> AddInventoryItemAsync(InventoryItemCreateDto dto, int supplierId);
    Task<InventoryItemResponseDto?> UpdateInventoryItemAsync(int itemId, InventoryItemCreateDto dto, int supplierId);
    Task<bool> DeleteInventoryItemAsync(int itemId, int supplierId);
    Task<List<SupplyRequestResponseDto>> GetOpenRequestsAsync(int supplierId);
    Task<QuotationResponseDto?> CreateQuotationAsync(QuotationCreateDto dto, int supplierId);
    Task<List<QuotationResponseDto>> GetMyQuotationsAsync(int supplierId);
    Task<List<OrderResponseDto>> GetMyOrdersAsync(int supplierId);
    Task<OrderResponseDto?> UpdateDeliveryStatusAsync(int orderId, UpdateDeliveryStatusDto dto, int supplierId);

    // used by the other services (InternalController)
    Task<List<QuotationResponseDto>> GetQuotationsForRequestsAsync(List<int> requestIds);
    Task<bool> ReviewQuotationsAsync(int requestId, List<int> approvedIds);
    Task<OrderResponseDto?> RegisterConfirmedOrderAsync(DeliveryOrderCreateDto dto);
    Task<List<OrderResponseDto>> SearchDeliveryOrdersAsync(OrderFilterDto filter);
}