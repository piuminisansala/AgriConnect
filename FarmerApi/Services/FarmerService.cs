using Microsoft.EntityFrameworkCore;
using FarmerApi.Data;
using FarmerApi.DTOs;
using FarmerApi.Entities;
using FarmerApi.IServices;
using AgriConnect.Shared.DTOs;

namespace FarmerApi.Services;

public class FarmerService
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

    // ---------- private helpers ----------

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
}
