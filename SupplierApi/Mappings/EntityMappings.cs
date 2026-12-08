using SupplierApi.DTOs;
using SupplierApi.Entities;

namespace SupplierApi.Mappings;

public static class EntityMappings
{
    public static QuotationResponseDto ToDto(this Quotation quotation)
    {
        return new QuotationResponseDto
        {
            Id = quotation.Id,
            SupplyRequestId = quotation.SupplyRequestId,
            ItemName = quotation.ItemName,
            SupplierId = quotation.SupplierId,
            SupplierName = quotation.Supplier?.Username ?? "Unknown",
            UnitPrice = quotation.UnitPrice,
            StockQuantity = quotation.StockQuantity,
            EstimatedDeliveryDate = quotation.EstimatedDeliveryDate,
            Status = quotation.Status,
            CreatedAt = quotation.CreatedAt
        };
    }
 // Id is the Order id from the farmer db
    public static OrderResponseDto ToDto(this DeliveryOrder order)
    {
        return new OrderResponseDto
        {
            Id = order.OrderId,
            SupplyRequestId = order.SupplyRequestId,
            ItemName = order.ItemName,
            Quantity = order.Quantity,
            FarmerId = order.FarmerId,
            FarmerName = order.FarmerName,
            SupplierId = order.SupplierId,
            SupplierName = order.Supplier?.Username ?? "Unknown",
            TotalPrice = order.TotalPrice,
            DeliveryStatus = order.DeliveryStatus,
            ConfirmedAt = order.ConfirmedAt,
            UpdatedAt = order.UpdatedAt
        };
    }
    public static InventoryItemResponseDto ToDto(this InventoryItem item)
    {
        return new InventoryItemResponseDto
        {
            Id = item.Id,
            ItemName = item.ItemName,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice,
            UpdatedAt = item.UpdatedAt
        };
    }
}
