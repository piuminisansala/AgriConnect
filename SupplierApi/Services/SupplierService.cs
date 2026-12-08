using Microsoft.EntityFrameworkCore;
using SupplierApi.Data;
using SupplierApi.DTOs;
using SupplierApi.Entities;
using SupplierApi.IServices;
using SupplierApi.Mappings;

namespace SupplierApi.Services;
public class SupplierService : ISupplierService
{
    private readonly SupplierDbContext _context;
    private readonly IFarmerDataApi _farmerApi;
    public SupplierService(SupplierDbContext context, IFarmerDataApi farmerApi)
    {
        _context = context;
        _farmerApi = farmerApi;
    }
    public async Task<List<InventoryItemResponseDto>> GetInventoryAsync(int supplierId)
    {
        var items = await _context.InventoryItems
            .Where(i => i.SupplierId == supplierId)
            .OrderBy(i => i.ItemName)
            .ToListAsync();
        return items.Select(i => i.ToDto()).ToList();
    }
    public async Task<InventoryItemResponseDto> AddInventoryItemAsync(InventoryItemCreateDto dto, int supplierId)
    {
        var item = new InventoryItem
        {
            SupplierId = supplierId,
            ItemName = dto.ItemName,
            Quantity = dto.Quantity,
            UnitPrice = dto.UnitPrice
        };
        _context.InventoryItems.Add(item);
        await _context.SaveChangesAsync();
        return item.ToDto();
    }
    public async Task<InventoryItemResponseDto?> UpdateInventoryItemAsync(int itemId, InventoryItemCreateDto dto, int supplierId)
    {
        var item = await _context.InventoryItems.FindAsync(itemId);

        if (item == null || item.SupplierId != supplierId)
            return null;
        item.ItemName = dto.ItemName;
        item.Quantity = dto.Quantity;
        item.UnitPrice = dto.UnitPrice;
        item.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return item.ToDto();
    }

    public async Task<bool> DeleteInventoryItemAsync(int itemId, int supplierId)
    {
        var item = await _context.InventoryItems.FindAsync(itemId);
        if (item == null || item.SupplierId != supplierId)
            return false;
        // can't delete items used in a quote
        if (await _context.Quotations.AnyAsync(q => q.InventoryItemId == itemId))
            return false;
        _context.InventoryItems.Remove(item);
        await _context.SaveChangesAsync();
        return true;
    }
     public async Task<List<SupplyRequestResponseDto>> GetOpenRequestsAsync(int supplierId)
    {
        // pending requests from my region that I haven't quoted yet
        var region = await GetRegionAsync(supplierId);
        var pending = await _farmerApi.GetRequestsAsync("Pending");
        var quotedIds = await _context.Quotations
            .Where(q => q.SupplierId == supplierId)
            .Select(q => q.SupplyRequestId)
            .ToListAsync();
        return pending
            .Where(r => r.FarmerRegion == region && !quotedIds.Contains(r.Id))
            .OrderBy(r => r.PreferredDate)
            .ToList();
    }
    public async Task<QuotationResponseDto?> CreateQuotationAsync(QuotationCreateDto dto, int supplierId)
    {
        var request = await _farmerApi.GetRequestAsync(dto.SupplyRequestId);

        if (request == null || request.Status != "Pending" || request.FarmerRegion != await GetRegionAsync(supplierId))
            return null;
        var item = await _context.InventoryItems.FindAsync(dto.InventoryItemId);
        if (item == null || item.SupplierId != supplierId || item.Quantity < request.Quantity)
            return null;
        if (dto.EstimatedDeliveryDate.Date < DateTime.UtcNow.Date)
            return null;
        if (await _context.Quotations.AnyAsync(q => q.SupplyRequestId == dto.SupplyRequestId && q.SupplierId == supplierId))
            return null;
        var quotation = new Quotation
        {
            SupplyRequestId = dto.SupplyRequestId,
            InventoryItemId = item.Id,
            ItemName = item.ItemName,
            SupplierId = supplierId,
            UnitPrice = dto.UnitPrice,
            StockQuantity = item.Quantity,
            EstimatedDeliveryDate = dto.EstimatedDeliveryDate,
            Status = "Submitted"
        };
        _context.Quotations.Add(quotation);
        await _context.SaveChangesAsync();
        var saved = await _context.Quotations
            .Include(q => q.Supplier)
            .FirstAsync(q => q.Id == quotation.Id);
        return saved.ToDto();
    }
    public async Task<List<QuotationResponseDto>> GetMyQuotationsAsync(int supplierId)
    {
        var quotations = await _context.Quotations
            .Include(q => q.Supplier)
            .Where(q => q.SupplierId == supplierId)
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync();
        return quotations.Select(q => q.ToDto()).ToList();
    }
    public async Task<List<OrderResponseDto>> GetMyOrdersAsync(int supplierId)
    {
        var orders = await _context.DeliveryOrders
            .Include(o => o.Supplier)
            .Where(o => o.SupplierId == supplierId)
            .OrderByDescending(o => o.ConfirmedAt)
            .ToListAsync();
        return orders.Select(o => o.ToDto()).ToList();
    }
    public async Task<OrderResponseDto?> UpdateDeliveryStatusAsync(int orderId, UpdateDeliveryStatusDto dto, int supplierId)
    {
        var order = await _context.DeliveryOrders
            .Include(o => o.Supplier)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);
        if (order == null || order.SupplierId != supplierId)
            return null;
        // Confirmed -> Dispatched -> Delivered, no skipping
        var nextStatus = order.DeliveryStatus switch
        {
            "Confirmed" => "Dispatched",
            "Dispatched" => "Delivered",
            _ => null
        };
        if (dto.Status != nextStatus)
            return null;
        order.DeliveryStatus = dto.Status;
        order.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return order.ToDto();
    }
    private Task<string?> GetRegionAsync(int supplierId) =>
        _context.Users.Where(u => u.Id == supplierId).Select(u => u.Region).FirstOrDefaultAsync();
}
