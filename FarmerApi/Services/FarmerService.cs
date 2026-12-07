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
}
