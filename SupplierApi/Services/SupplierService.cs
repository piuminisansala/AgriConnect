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