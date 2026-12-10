using AgriConnect.Shared.DTOs;

namespace OfficerApi.IServices;

// calls SupplierApi over HTTP
public interface ISupplierApiClient
{
    Task<List<QuotationResponseDto>> GetQuotationsForRequestsAsync(List<int> requestIds);
    // false if SupplierApi is not running
    Task<bool> ReviewQuotationsAsync(int requestId, List<int> approvedIds);
}
