using AgriConnect.Shared.DTOs;

namespace SupplierApi.IServices;

// calls FarmerApi over HTTP
public interface IFarmerApiClient
{
    Task<SupplyRequestResponseDto?> GetSupplyRequestAsync(int requestId);
    Task<List<SupplyRequestResponseDto>> GetSupplyRequestsAsync(string status);
}