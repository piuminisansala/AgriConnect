using Microsoft.EntityFrameworkCore;
using FarmerApi.Data;
using FarmerApi.DTOs;
using FarmerApi.Entities;
using FarmerApi.IServices;
using AgriConnect.Shared.DTOs;

namespace FarmerApi.Services;

public class FarmerService : IFarmerService
{
    private readonly FarmerDbContext _context;
    private readonly ISupplierApiClient _supplierApi;
    private readonly IWebHostEnvironment _env;

    public FarmerService(FarmerDbContext context, ISupplierApiClient supplierApi, IWebHostEnvironment env)
    {
        _context = context;
        _supplierApi = supplierApi;
        _env = env;
    }

    public async Task<SupplyRequestResponseDto?> CreateSupplyRequestAsync(SupplyRequestCreateDto dto, int farmerId)
    {
        if (dto.PreferredDate.Date < DateTime.UtcNow.Date)
            return null;

        var request = new SupplyRequest
        {
            FarmerId = farmerId,
            ItemName = dto.ItemName,
            Quantity = dto.Quantity,
            DeliveryLocation = dto.DeliveryLocation,
            PreferredDate = dto.PreferredDate,
            Status = "Pending"
        };

        _context.SupplyRequests.Add(request);
        await _context.SaveChangesAsync();

        return await GetSupplyRequestAsync(request.Id);
    }

    public async Task<List<SupplyRequestResponseDto>> GetMySupplyRequestsAsync(int farmerId)
    {
        var requests = await _context.SupplyRequests
            .Include(r => r.Farmer)
            .Where(r => r.FarmerId == farmerId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        // quotations are in the supplier database
        var requestIds = new List<int>();
        foreach (var request in requests)
        {
            requestIds.Add(request.Id);
        }
        var quotations = await _supplierApi.GetQuotationsForRequestsAsync(requestIds);

        var responseList = new List<SupplyRequestResponseDto>();

        foreach (var request in requests)
        {
            responseList.Add(MapToSupplyRequestResponseDto(request, quotations));
        }

        return responseList;
    }

    public async Task<SupplyRequestResponseDto?> GetSupplyRequestByIdAsync(int requestId, int farmerId)
    {
        var request = await _context.SupplyRequests
            .Include(r => r.Farmer)
            .FirstOrDefaultAsync(r => r.Id == requestId);

        if (request == null || request.FarmerId != farmerId)
            return null;

        var quotations = await _supplierApi.GetQuotationsForRequestsAsync(new List<int> { request.Id });

        return MapToSupplyRequestResponseDto(request, quotations);
    }

    public async Task<OrderResponseDto?> ConfirmOrderAsync(int requestId, int quotationId, int farmerId)
    {
        var request = await _context.SupplyRequests
            .Include(r => r.Farmer)
            .FirstOrDefaultAsync(r => r.Id == requestId);

        // must be the owner and approved by the officer
        if (request == null || request.FarmerId != farmerId || request.Status != "Approved")
            return null;

        var quotations = await _supplierApi.GetQuotationsForRequestsAsync(new List<int> { requestId });

        QuotationResponseDto? selected = null;
        foreach (var quotation in quotations)
        {
            if (quotation.Id == quotationId)
                selected = quotation;
        }

        // only officer approved quotes (Selected = retry after a timeout)
        if (selected == null || (selected.Status != "Approved" && selected.Status != "Selected"))
            return null;

        var order = new Order
        {
            SupplyRequestId = request.Id,
            QuotationId = selected.Id,
            FarmerId = farmerId,
            SupplierId = selected.SupplierId,
            TotalPrice = selected.UnitPrice * request.Quantity
        };

        request.Status = "Confirmed";
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // tell SupplierApi so it creates the delivery
        var deliveryOrder = new DeliveryOrderCreateDto
        {
            OrderId = order.Id,
            SupplyRequestId = request.Id,
            QuotationId = selected.Id,
            SupplierId = selected.SupplierId,
            FarmerId = farmerId,
            FarmerName = request.Farmer?.Username ?? "Unknown",
            Quantity = request.Quantity,
            TotalPrice = order.TotalPrice,
            ConfirmedAt = order.ConfirmedAt
        };

        var delivery = await _supplierApi.RegisterConfirmedOrderAsync(deliveryOrder);

        // supplier failed (no stock or not running) -> undo so the farmer can try again
        if (delivery == null)
        {
            _context.Orders.Remove(order);
            request.Status = "Approved";
            await _context.SaveChangesAsync();
            return null;
        }

        var savedOrder = await _context.Orders
            .Include(o => o.SupplyRequest)
            .Include(o => o.Farmer)
            .FirstAsync(o => o.Id == order.Id);

        return MapToOrderResponseDto(savedOrder, new List<OrderResponseDto> { delivery });
    }

    public async Task<List<OrderResponseDto>> GetMyOrdersAsync(int farmerId)
    {
        var orders = await _context.Orders
            .Include(o => o.SupplyRequest)
            .Include(o => o.Farmer)
            .Where(o => o.FarmerId == farmerId)
            .OrderByDescending(o => o.ConfirmedAt)
            .ToListAsync();

        // delivery status is in the supplier database
        var orderIds = new List<int>();
        foreach (var order in orders)
        {
            orderIds.Add(order.Id);
        }
        var deliveries = await _supplierApi.GetDeliveryOrdersAsync(orderIds);

        var responseList = new List<OrderResponseDto>();

        foreach (var order in orders)
        {
            responseList.Add(MapToOrderResponseDto(order, deliveries));
        }

        return responseList;
    }

    public async Task<CropListingResponseDto?> CreateCropListingAsync(CropListingCreateDto dto, int farmerId)
    {
        var crop = new CropListing
        {
            FarmerId = farmerId,
            CropName = dto.CropName,
            QuantityKg = dto.QuantityKg,
            PricePerKg = dto.PricePerKg,
            Location = dto.Location,
            ContactPhone = dto.ContactPhone,
            Description = dto.Description
        };

        _context.CropListings.Add(crop);
        await _context.SaveChangesAsync();

        return await GetCropListingResponseDtoAsync(crop.Id);
    }

    public async Task<List<CropListingResponseDto>> GetMyCropListingsAsync(int farmerId)
    {
        var crops = await _context.CropListings
            .Include(c => c.Farmer)
            .Where(c => c.FarmerId == farmerId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        var responseList = new List<CropListingResponseDto>();

        foreach (var crop in crops)
        {
            responseList.Add(MapToCropListingResponseDto(crop));
        }

        return responseList;
    }

    public async Task<CropListingResponseDto?> MarkCropSoldAsync(int cropId, int farmerId)
    {
        var crop = await _context.CropListings.FindAsync(cropId);

        if (crop == null || crop.FarmerId != farmerId)
            return null;

        crop.Status = "Sold";
        await _context.SaveChangesAsync();

        return await GetCropListingResponseDtoAsync(cropId);
    }

    public async Task<bool> DeleteCropListingAsync(int cropId, int farmerId)
    {
        var crop = await _context.CropListings.FindAsync(cropId);

        if (crop == null || crop.FarmerId != farmerId)
            return false;

        _context.CropListings.Remove(crop);
        await _context.SaveChangesAsync();

        return true;
    }

    // file goes to wwwroot/images/crops, only the path is saved in the db
    public async Task<CropListingResponseDto?> UpdateCropImageAsync(int cropId, int farmerId, IFormFile image)
    {
        var crop = await _context.CropListings.FindAsync(cropId);

        if (crop == null || crop.FarmerId != farmerId)
            return null;

        // new name every time so the browser doesn't show the old cached photo
        var fileName = "crop-" + crop.Id + "-" + DateTime.UtcNow.Ticks + Path.GetExtension(image.FileName).ToLower();
        var folder = Path.Combine(_env.WebRootPath, "images", "crops");
        Directory.CreateDirectory(folder);

        using (var stream = File.Create(Path.Combine(folder, fileName)))
        {
            await image.CopyToAsync(stream);
        }

        crop.ImageUrl = "/images/crops/" + fileName;
        await _context.SaveChangesAsync();

        return await GetCropListingResponseDtoAsync(cropId);
    }

    public async Task<List<CropListingResponseDto>> GetAvailableCropListingsAsync()
    {
        var crops = await _context.CropListings
            .Include(c => c.Farmer)
            .Where(c => c.Status == "Available")
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        var responseList = new List<CropListingResponseDto>();

        foreach (var crop in crops)
        {
            responseList.Add(MapToCropListingResponseDto(crop));
        }

        return responseList;
    }

    // ---------- used by the other services ----------

    public async Task<SupplyRequestResponseDto?> GetSupplyRequestAsync(int requestId)
    {
        var request = await _context.SupplyRequests
            .Include(r => r.Farmer)
            .FirstOrDefaultAsync(r => r.Id == requestId);

        if (request == null)
            return null;

        return MapToSupplyRequestResponseDto(request, new List<QuotationResponseDto>());
    }

    public async Task<List<SupplyRequestResponseDto>> SearchSupplyRequestsAsync(RequestFilterDto filter)
    {
        var query = _context.SupplyRequests
            .Include(r => r.Farmer)
            .AsQueryable();

        if (filter.Status != null)
            query = query.Where(r => r.Status == filter.Status);

        if (filter.Ids != null)
            query = query.Where(r => filter.Ids.Contains(r.Id));

        var requests = await query
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var responseList = new List<SupplyRequestResponseDto>();

        foreach (var request in requests)
        {
            responseList.Add(MapToSupplyRequestResponseDto(request, new List<QuotationResponseDto>()));
        }

        return responseList;
    }

    public async Task<bool> ApplyOfficerDecisionAsync(int requestId, OfficerDecisionDto dto)
    {
        var request = await _context.SupplyRequests.FindAsync(requestId);

        // false if someone already reviewed it
        if (request == null || request.Status != "Pending")
            return false;

        request.Status = dto.Status;
        request.OfficerId = dto.OfficerId;
        request.ComplianceStatus = dto.ComplianceStatus;
        request.OfficerRemarks = dto.Remarks;
        await _context.SaveChangesAsync();

        return true;
    }

    // ---------- private helpers ----------

    private async Task<CropListingResponseDto?> GetCropListingResponseDtoAsync(int cropId)
    {
        var crop = await _context.CropListings
            .Include(c => c.Farmer)
            .FirstOrDefaultAsync(c => c.Id == cropId);

        if (crop == null)
            return null;

        return MapToCropListingResponseDto(crop);
    }

    // quotations come from SupplierApi, only the ones for this request are added
    private SupplyRequestResponseDto MapToSupplyRequestResponseDto(SupplyRequest request, List<QuotationResponseDto> quotations)
    {
        var requestQuotations = new List<QuotationResponseDto>();

        foreach (var quotation in quotations)
        {
            if (quotation.SupplyRequestId == request.Id)
                requestQuotations.Add(quotation);
        }

        return new SupplyRequestResponseDto
        {
            Id = request.Id,
            FarmerId = request.FarmerId,
            FarmerName = request.Farmer?.Username ?? "Unknown",
            FarmerRegion = request.Farmer?.Region,
            ItemName = request.ItemName,
            Quantity = request.Quantity,
            DeliveryLocation = request.DeliveryLocation,
            PreferredDate = request.PreferredDate,
            Status = request.Status,
            ComplianceStatus = request.ComplianceStatus,
            OfficerRemarks = request.OfficerRemarks,
            CreatedAt = request.CreatedAt,
            // cheapest first
            Quotations = requestQuotations.OrderBy(q => q.UnitPrice).ToList()
        };
    }

    // delivery info (supplier name, delivery status) comes from SupplierApi
    private OrderResponseDto MapToOrderResponseDto(Order order, List<OrderResponseDto> deliveries)
    {
        OrderResponseDto? delivery = null;

        foreach (var item in deliveries)
        {
            if (item.Id == order.Id)
                delivery = item;
        }

        return new OrderResponseDto
        {
            Id = order.Id,
            SupplyRequestId = order.SupplyRequestId,
            ItemName = order.SupplyRequest?.ItemName ?? string.Empty,
            Quantity = order.SupplyRequest?.Quantity ?? 0,
            FarmerId = order.FarmerId,
            FarmerName = order.Farmer?.Username ?? "Unknown",
            SupplierId = order.SupplierId,
            SupplierName = delivery?.SupplierName ?? "Unknown",
            TotalPrice = order.TotalPrice,
            DeliveryStatus = delivery?.DeliveryStatus ?? "Confirmed",
            ConfirmedAt = order.ConfirmedAt,
            UpdatedAt = delivery?.UpdatedAt ?? order.ConfirmedAt
        };
    }

    private CropListingResponseDto MapToCropListingResponseDto(CropListing crop)
    {
        return new CropListingResponseDto
        {
            Id = crop.Id,
            FarmerId = crop.FarmerId,
            FarmerName = crop.Farmer?.Username ?? "Unknown",
            FarmerRegion = crop.Farmer?.Region,
            CropName = crop.CropName,
            QuantityKg = crop.QuantityKg,
            PricePerKg = crop.PricePerKg,
            Location = crop.Location,
            ContactPhone = crop.ContactPhone,
            Description = crop.Description,
            ImageUrl = crop.ImageUrl,
            Status = crop.Status,
            CreatedAt = crop.CreatedAt
        };
    }
}
