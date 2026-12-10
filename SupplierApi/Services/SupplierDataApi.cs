using Microsoft.EntityFrameworkCore;
using SupplierApi.Data;
using SupplierApi.DTOs;
using SupplierApi.Entities;
using SupplierApi.IServices;
using SupplierApi.Mappings;

namespace SupplierApi.Services;
public class SupplierDataApi : ISupplierDataApi
{
    private readonly SupplierDbContext _context;
    public SupplierDataApi(SupplierDbContext context)
    {
        _context = context;
    }
    public async Task<List<QuotationResponseDto>> GetQuotationsForRequestsAsync(IEnumerable<int> requestIds)
    {
        var ids = requestIds.Distinct().ToList();
        if (ids.Count == 0)
            return new List<QuotationResponseDto>();
        var quotations = await _context.Quotations
            .Include(q => q.Supplier)
            .AsNoTracking()
            .Where(q => ids.Contains(q.SupplyRequestId))
            .ToListAsync();
        return quotations.Select(q => q.ToDto()).ToList();
    }
    public async Task ReviewQuotationsAsync(int requestId, List<int> approvedIds)
    {
        var quotations = await _context.Quotations
            .Where(q => q.SupplyRequestId == requestId)
            .ToListAsync();
        foreach (var quotation in quotations)
        {
            quotation.Status = approvedIds.Contains(quotation.Id) ? "Approved" : "Rejected";
        }
        await _context.SaveChangesAsync();
    }
    public async Task<OrderResponseDto?> RegisterConfirmedOrderAsync(DeliveryOrderCreateDto dto)
    {
        // retry after a timeout: replace the old delivery instead of adding a second one
        var existing = await _context.DeliveryOrders
            .Include(d => d.Quotation!.InventoryItem)
            .FirstOrDefaultAsync(d => d.SupplyRequestId == dto.SupplyRequestId);
        if (existing != null)
        {
            if (existing.DeliveryStatus != "Confirmed")
                return null;
            // give the stock back first
            existing.Quotation!.InventoryItem!.Quantity += existing.Quantity;
            _context.DeliveryOrders.Remove(existing);
        }
        var quotations = await _context.Quotations
            .Include(q => q.InventoryItem)
            .Where(q => q.SupplyRequestId == dto.SupplyRequestId)
            .ToListAsync();
        // stock might be gone by now
        var item = quotations.FirstOrDefault(q => q.Id == dto.QuotationId)?.InventoryItem;
        if (item == null || item.Quantity < dto.Quantity)
            return null;
        item.Quantity -= dto.Quantity;
        item.UpdatedAt = DateTime.UtcNow;
        foreach (var quotation in quotations)
        {
            quotation.Status = quotation.Id == dto.QuotationId ? "Selected" : "Rejected";
        }
        _context.DeliveryOrders.Add(new DeliveryOrder
        {
            OrderId = dto.OrderId,
            SupplyRequestId = dto.SupplyRequestId,
            QuotationId = dto.QuotationId,
            SupplierId = dto.SupplierId,
            FarmerId = dto.FarmerId,
            FarmerName = dto.FarmerName,
            ItemName = item.ItemName,
            Quantity = dto.Quantity,
            TotalPrice = dto.TotalPrice,
            DeliveryStatus = "Confirmed",
            ConfirmedAt = dto.ConfirmedAt,
            UpdatedAt = dto.ConfirmedAt
        });
        await _context.SaveChangesAsync();
        var saved = await _context.DeliveryOrders
            .Include(d => d.Supplier)
            .FirstAsync(d => d.OrderId == dto.OrderId);
        return saved.ToDto();
    }
    public async Task<List<OrderResponseDto>> GetDeliveryOrdersAsync(IEnumerable<int>? orderIds = null)
    {
        var query = _context.DeliveryOrders.Include(d => d.Supplier).AsNoTracking();
        if (orderIds != null)
        {
            var ids = orderIds.ToList();
            query = query.Where(d => ids.Contains(d.OrderId));
        }
        var orders = await query
            .OrderByDescending(d => d.ConfirmedAt)
            .ToListAsync();
        return orders.Select(d => d.ToDto()).ToList();
    }
    public async Task<SupplierStatsDto> GetStatsAsync()
    {
        return new SupplierStatsDto
        {
            TotalQuotations = await _context.Quotations.CountAsync(),
            DeliveredOrders = await _context.DeliveryOrders.CountAsync(d => d.DeliveryStatus == "Delivered")
        };
    }
}
