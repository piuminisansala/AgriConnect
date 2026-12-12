using Microsoft.EntityFrameworkCore;
using OfficerApi.Data;
using OfficerApi.DTOs;
using OfficerApi.Entities;
using OfficerApi.IServices;
using AgriConnect.Shared.DTOs;

namespace OfficerApi.Services;

public class OfficerService : IOfficerService
{
    private readonly OfficerDbContext _context;
    private readonly IFarmerApiClient _farmerApi;
    private readonly ISupplierApiClient _supplierApi;

    public OfficerService(OfficerDbContext context, IFarmerApiClient farmerApi, ISupplierApiClient supplierApi)
    {
        _context = context;
        _farmerApi = farmerApi;
        _supplierApi = supplierApi;
    }

    public async Task<List<SupplyRequestResponseDto>> GetPendingRequestsAsync(int officerId)
    {
        var requests = await GetRegionRequestsAsync(officerId, "Pending");
        await AddQuotationsAsync(requests);

        // oldest first
        return requests.OrderBy(r => r.CreatedAt).ToList();
    }

    public async Task<List<SupplyRequestResponseDto>> GetAllRequestsAsync(int officerId)
    {
        var requests = await GetRegionRequestsAsync(officerId, null);
        await AddQuotationsAsync(requests);

        return requests;
    }

    public async Task<List<SupplyRequestResponseDto>> GetReviewedRequestsAsync(int officerId)
    {
        var reviewedIds = await _context.Verifications
            .Where(v => v.OfficerId == officerId)
            .Select(v => v.SupplyRequestId)
            .ToListAsync();

        var filter = new RequestFilterDto { Ids = reviewedIds };
        var requests = await _farmerApi.GetSupplyRequestsAsync(filter);
        await AddQuotationsAsync(requests);

        return requests;
    }

    public async Task<SupplyRequestResponseDto?> VerifyRequestAsync(int requestId, VerifyRequestDto dto, int officerId)
    {
        if (dto.Status != "Approved" && dto.Status != "Rejected")
            return null;

        if (dto.ComplianceStatus != "Compliant" && dto.ComplianceStatus != "Non-compliant")
            return null;

        // a non-compliant request can't be approved
        if (dto.Status == "Approved" && dto.ComplianceStatus != "Compliant")
            return null;

        var request = await _farmerApi.GetSupplyRequestAsync(requestId);
        var region = await GetRegionAsync(officerId);

        // must be pending and in the officer's region
        if (request == null || request.Status != "Pending" || request.FarmerRegion != region)
            return null;

        var quotations = await _supplierApi.GetQuotationsForRequestsAsync(new List<int> { requestId });

        // the quotations the farmer is allowed to pick from (none when rejected)
        var approvedIds = new List<int>();
        if (dto.Status == "Approved")
        {
            foreach (var id in dto.ApprovedQuotationIds)
            {
                if (!approvedIds.Contains(id))
                    approvedIds.Add(id);
            }

            // an approval needs at least one quotation, and every id must belong to this request
            if (approvedIds.Count == 0)
                return null;

            foreach (var id in approvedIds)
            {
                if (!quotations.Any(q => q.Id == id))
                    return null;
            }
        }

        // supplier side first, if something fails after this the officer can just retry
        if (!await _supplierApi.ReviewQuotationsAsync(requestId, approvedIds))
            return null;

        // FarmerApi says no if someone already reviewed it
        var decision = new OfficerDecisionDto
        {
            Status = dto.Status,
            OfficerId = officerId,
            ComplianceStatus = dto.ComplianceStatus,
            Remarks = dto.Remarks
        };

        if (!await _farmerApi.ApplyOfficerDecisionAsync(requestId, decision))
            return null;

        var verification = new Verification
        {
            SupplyRequestId = requestId,
            OfficerId = officerId,
            Decision = dto.Status,
            ComplianceStatus = dto.ComplianceStatus,
            Remarks = dto.Remarks
        };

        _context.Verifications.Add(verification);
        await _context.SaveChangesAsync();

        // return the request with the new statuses
        foreach (var quotation in quotations)
        {
            if (approvedIds.Contains(quotation.Id))
                quotation.Status = "Approved";
            else
                quotation.Status = "Rejected";
        }

        request.Status = dto.Status;
        request.ComplianceStatus = dto.ComplianceStatus;
        request.OfficerRemarks = dto.Remarks;
        request.Quotations = quotations.OrderBy(q => q.UnitPrice).ToList();

        return request;
    }

    public async Task<List<RecommendationResponseDto>> GetRecommendationsAsync(string region)
    {
        var recommendations = await _context.Recommendations
            .Include(r => r.Officer)
            .Where(r => r.Region == region)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var responseList = new List<RecommendationResponseDto>();

        foreach (var recommendation in recommendations)
        {
            responseList.Add(MapToRecommendationResponseDto(recommendation));
        }

        return responseList;
    }

    public async Task<RecommendationResponseDto?> CreateRecommendationAsync(RecommendationCreateDto dto, int officerId)
    {
        var region = await GetRegionAsync(officerId);

        if (string.IsNullOrEmpty(region))
            return null;

        var recommendation = new Recommendation
        {
            OfficerId = officerId,
            Region = region,
            Title = dto.Title,
            Content = dto.Content
        };

        _context.Recommendations.Add(recommendation);
        await _context.SaveChangesAsync();

        var savedRecommendation = await _context.Recommendations
            .Include(r => r.Officer)
            .FirstAsync(r => r.Id == recommendation.Id);

        return MapToRecommendationResponseDto(savedRecommendation);
    }

    // ---------- private helpers ----------

    // quotations are in the supplier database
    private async Task AddQuotationsAsync(List<SupplyRequestResponseDto> requests)
    {
        var requestIds = new List<int>();
        foreach (var request in requests)
        {
            requestIds.Add(request.Id);
        }

        var quotations = await _supplierApi.GetQuotationsForRequestsAsync(requestIds);

        foreach (var request in requests)
        {
            var requestQuotations = new List<QuotationResponseDto>();

            foreach (var quotation in quotations)
            {
                if (quotation.SupplyRequestId == request.Id)
                    requestQuotations.Add(quotation);
            }

            // cheapest first
            request.Quotations = requestQuotations.OrderBy(q => q.UnitPrice).ToList();
        }
    }

    // officers only see their own region
    private async Task<List<SupplyRequestResponseDto>> GetRegionRequestsAsync(int officerId, string? status)
    {
        var region = await GetRegionAsync(officerId);

        var filter = new RequestFilterDto { Status = status };
        var requests = await _farmerApi.GetSupplyRequestsAsync(filter);

        var regionRequests = new List<SupplyRequestResponseDto>();

        foreach (var request in requests)
        {
            if (request.FarmerRegion == region)
                regionRequests.Add(request);
        }

        return regionRequests;
    }

    private async Task<string?> GetRegionAsync(int officerId)
    {
        var officer = await _context.Users.FindAsync(officerId);
        return officer?.Region;
    }

    private RecommendationResponseDto MapToRecommendationResponseDto(Recommendation recommendation)
    {
        return new RecommendationResponseDto
        {
            Id = recommendation.Id,
            Title = recommendation.Title,
            Content = recommendation.Content,
            Region = recommendation.Region,
            OfficerName = recommendation.Officer?.Username ?? "Unknown",
            CreatedAt = recommendation.CreatedAt
        };
    }
}
