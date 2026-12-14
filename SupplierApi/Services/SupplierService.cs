using Microsoft.EntityFrameworkCore;
using SupplierApi.Data;
using SupplierApi.DTOs;
using SupplierApi.Entities;
using SupplierApi.IServices;
using AgriConnect.Shared.DTOs;

namespace SupplierApi.Services;

public class SupplierService : ISupplierService
{
    private readonly SupplierDbContext _context;
    private readonly IFarmerApiClient _farmerApi;

    public SupplierService(SupplierDbContext context, IFarmerApiClient farmerApi)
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

        var responseList = new List<InventoryItemResponseDto>();

        foreach (var item in items)
        {
            responseList.Add(MapToInventoryItemResponseDto(item));
        }

        return responseList;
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

        return MapToInventoryItemResponseDto(item);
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

        return MapToInventoryItemResponseDto(item);
    }

    public async Task<bool> DeleteInventoryItemAsync(int itemId, int supplierId)
    {
        var item = await _context.InventoryItems.FindAsync(itemId);

        if (item == null || item.SupplierId != supplierId)
            return false;

        // can't delete items used in a quotation
        if (await _context.Quotations.AnyAsync(q => q.InventoryItemId == itemId))
            return false;

        _context.InventoryItems.Remove(item);
        await _context.SaveChangesAsync();

        return true;
    }

    // pending requests from my region that I haven't quoted yet
    public async Task<List<SupplyRequestResponseDto>> GetOpenRequestsAsync(int supplierId)
    {
        var region = await GetRegionAsync(supplierId);
        var pendingRequests = await _farmerApi.GetSupplyRequestsAsync("Pending");

        var quotedRequestIds = await _context.Quotations
            .Where(q => q.SupplierId == supplierId)
            .Select(q => q.SupplyRequestId)
            .ToListAsync();

        var openRequests = new List<SupplyRequestResponseDto>();

        foreach (var request in pendingRequests)
        {
            if (request.FarmerRegion == region && !quotedRequestIds.Contains(request.Id))
                openRequests.Add(request);
        }

        // earliest preferred date first
        return openRequests.OrderBy(r => r.PreferredDate).ToList();
    }

    public async Task<QuotationResponseDto?> CreateQuotationAsync(QuotationCreateDto dto, int supplierId)
    {
        var request = await _farmerApi.GetSupplyRequestAsync(dto.SupplyRequestId);
        var region = await GetRegionAsync(supplierId);

        // the request must be pending and in my region
        if (request == null || request.Status != "Pending" || request.FarmerRegion != region)
            return null;

        // the item must be mine and have enough stock
        var item = await _context.InventoryItems.FindAsync(dto.InventoryItemId);
        if (item == null || item.SupplierId != supplierId || item.Quantity < request.Quantity)
            return null;

        if (dto.EstimatedDeliveryDate.Date < DateTime.UtcNow.Date)
            return null;

        // only one quotation per request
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

        return await GetQuotationResponseDtoAsync(quotation.Id);
    }

    public async Task<List<QuotationResponseDto>> GetMyQuotationsAsync(int supplierId)
    {
        var quotations = await _context.Quotations
            .Include(q => q.Supplier)
            .Where(q => q.SupplierId == supplierId)
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync();

        var responseList = new List<QuotationResponseDto>();

        foreach (var quotation in quotations)
        {
            responseList.Add(MapToQuotationResponseDto(quotation));
        }

        return responseList;
    }

    public async Task<List<OrderResponseDto>> GetMyOrdersAsync(int supplierId)
    {
        var orders = await _context.DeliveryOrders
            .Include(d => d.Supplier)
            .Where(d => d.SupplierId == supplierId)
            .OrderByDescending(d => d.ConfirmedAt)
            .ToListAsync();

        var responseList = new List<OrderResponseDto>();

        foreach (var order in orders)
        {
            responseList.Add(MapToOrderResponseDto(order));
        }

        return responseList;
    }

    public async Task<OrderResponseDto?> UpdateDeliveryStatusAsync(int orderId, UpdateDeliveryStatusDto dto, int supplierId)
    {
        var order = await _context.DeliveryOrders
            .Include(d => d.Supplier)
            .FirstOrDefaultAsync(d => d.OrderId == orderId);

        if (order == null || order.SupplierId != supplierId)
            return null;

        // Confirmed -> Dispatched -> Delivered, no skipping
        if (order.DeliveryStatus == "Confirmed" && dto.Status != "Dispatched")
            return null;

        if (order.DeliveryStatus == "Dispatched" && dto.Status != "Delivered")
            return null;

        if (order.DeliveryStatus == "Delivered")
            return null;

        order.DeliveryStatus = dto.Status;
        order.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return MapToOrderResponseDto(order);
    }

    // ---------- used by the other services ----------

    public async Task<List<QuotationResponseDto>> GetQuotationsForRequestsAsync(List<int> requestIds)
    {
        var quotations = await _context.Quotations
            .Include(q => q.Supplier)
            .Where(q => requestIds.Contains(q.SupplyRequestId))
            .ToListAsync();

        var responseList = new List<QuotationResponseDto>();

        foreach (var quotation in quotations)
        {
            responseList.Add(MapToQuotationResponseDto(quotation));
        }

        return responseList;
    }

    // the officer chose which quotations the farmer can pick from
    public async Task<bool> ReviewQuotationsAsync(int requestId, List<int> approvedIds)
    {
        var quotations = await _context.Quotations
            .Where(q => q.SupplyRequestId == requestId)
            .ToListAsync();

        foreach (var quotation in quotations)
        {
            if (approvedIds.Contains(quotation.Id))
                quotation.Status = "Approved";
            else
                quotation.Status = "Rejected";
        }

        await _context.SaveChangesAsync();

        return true;
    }

    // farmer confirmed: chosen quotation -> Selected, others -> Rejected, and the delivery is created
    public async Task<OrderResponseDto?> RegisterConfirmedOrderAsync(DeliveryOrderCreateDto dto)
    {
        // retry after a timeout: replace the old delivery instead of adding a second one
        var existing = await _context.DeliveryOrders
            .Include(d => d.Quotation!)
            .ThenInclude(q => q.InventoryItem)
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

        Quotation? selected = null;
        foreach (var quotation in quotations)
        {
            if (quotation.Id == dto.QuotationId)
                selected = quotation;
        }

        // stock might be gone by now
        var item = selected?.InventoryItem;
        if (item == null || item.Quantity < dto.Quantity)
            return null;

        item.Quantity -= dto.Quantity;
        item.UpdatedAt = DateTime.UtcNow;

        foreach (var quotation in quotations)
        {
            if (quotation.Id == dto.QuotationId)
                quotation.Status = "Selected";
            else
                quotation.Status = "Rejected";
        }

        var deliveryOrder = new DeliveryOrder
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
        };

        _context.DeliveryOrders.Add(deliveryOrder);
        await _context.SaveChangesAsync();

        var savedOrder = await _context.DeliveryOrders
            .Include(d => d.Supplier)
            .FirstAsync(d => d.OrderId == dto.OrderId);

        return MapToOrderResponseDto(savedOrder);
    }

    public async Task<List<OrderResponseDto>> SearchDeliveryOrdersAsync(OrderFilterDto filter)
    {
        var query = _context.DeliveryOrders
            .Include(d => d.Supplier)
            .AsQueryable();

        // no ids = all orders (used by AdminApi)
        if (filter.Ids != null)
            query = query.Where(d => filter.Ids.Contains(d.OrderId));

        var orders = await query
            .OrderByDescending(d => d.ConfirmedAt)
            .ToListAsync();

        var responseList = new List<OrderResponseDto>();

        foreach (var order in orders)
        {
            responseList.Add(MapToOrderResponseDto(order));
        }

        return responseList;
    }

    // ---------- private helpers ----------

    private async Task<string?> GetRegionAsync(int supplierId)
    {
        var supplier = await _context.Users.FindAsync(supplierId);
        return supplier?.Region;
    }

    private async Task<QuotationResponseDto?> GetQuotationResponseDtoAsync(int quotationId)
    {
        var quotation = await _context.Quotations
            .Include(q => q.Supplier)
            .FirstOrDefaultAsync(q => q.Id == quotationId);

        if (quotation == null)
            return null;

        return MapToQuotationResponseDto(quotation);
    }

    private QuotationResponseDto MapToQuotationResponseDto(Quotation quotation)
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

    // Id is the Order id from the farmer database
    private OrderResponseDto MapToOrderResponseDto(DeliveryOrder order)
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

    private InventoryItemResponseDto MapToInventoryItemResponseDto(InventoryItem item)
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