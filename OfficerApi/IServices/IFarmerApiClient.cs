using AgriConnect.Shared.DTOs;

namespace OfficerApi.IServices;

// calls FarmerApi over HTTP
public interface IFarmerApiClient
{
    Task<SupplyRequestResponseDto?> GetSupplyRequestAsync(int requestId);
    Task<List<SupplyRequestResponseDto>> GetSupplyRequestsAsync(RequestFilterDto filter);
    // false if the request is not Pending anymore (or FarmerApi is not running)
    Task<bool> ApplyOfficerDecisionAsync(int requestId, OfficerDecisionDto dto);
}
