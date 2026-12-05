using AdminApi.DTOs;
using AgriConnect.Shared.DTOs;

namespace AdminApi.IServices;

// calls FarmerApi over HTTP
public interface IFarmerApiClient
{
    Task<List<SupplyRequestResponseDto>> GetAllSupplyRequestsAsync();
    Task<List<CropListingResponseDto>> GetAvailableCropListingsAsync();
}
