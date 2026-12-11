using SupplierApi.DTOs;

namespace SupplierApi.IServices;

public interface ISupplierService
{
    Task<List<InventoryItemResponseDto>>GetInventoryAsync(int supplierId);
    Task<InventoryItemResponseDto>AddInventoryItemAsync(InventoryItemCreateDto dto, int supplierId);
    Task<InventoryItemResponseDto?>UpdateInventoryItemAsync(int itemId, InventoryItemCreateDto dto, int supplierId);
    Task<bool>DeleteInventoryItemAsync(int itemId, int supplierId);
    Task<List<SupplyRequestResponseDto>>GetOpenRequestsAsync(int supplierId);
    Task<QuotationResponseDto?>CreateQuotationAsync(QuotationCreateDto dto, int supplierId);
    Task<List<QuotationResponseDto>>GetMyQuotationsAsync(int supplierId);
    Task<List<OrderResponseDto>>GetMyOrdersAsync(int supplierId);
    Task<OrderResponseDto?>UpdateDeliveryStatusAsync(int orderId, UpdateDeliveryStatusDto dto, int supplierId);
}
