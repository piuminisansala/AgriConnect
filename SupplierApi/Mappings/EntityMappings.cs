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
}