using FarmerApi.DTOs;
using AgriConnect.Shared.DTOs;

namespace FarmerApi.IServices;

public interface IFarmerService
{
    // used by the farmer
    Task<SupplyRequestResponseDto?> CreateSupplyRequestAsync(SupplyRequestCreateDto dto, int farmerId);
    Task<List<SupplyRequestResponseDto>> GetMySupplyRequestsAsync(int farmerId);
    Task<SupplyRequestResponseDto?> GetSupplyRequestByIdAsync(int requestId, int farmerId);
    Task<OrderResponseDto?> ConfirmOrderAsync(int requestId, int quotationId, int farmerId);
    Task<List<OrderResponseDto>> GetMyOrdersAsync(int farmerId);
    Task<CropListingResponseDto?> CreateCropListingAsync(CropListingCreateDto dto, int farmerId);
    Task<List<CropListingResponseDto>> GetMyCropListingsAsync(int farmerId);
    Task<CropListingResponseDto?> MarkCropSoldAsync(int cropId, int farmerId);
    Task<bool> DeleteCropListingAsync(int cropId, int farmerId);
    Task<CropListingResponseDto?> UpdateCropImageAsync(int cropId, int farmerId, IFormFile image);

    // used by the public marketplace
    Task<List<CropListingResponseDto>> GetAvailableCropListingsAsync();

    // used by the other services (InternalController)
    Task<SupplyRequestResponseDto?> GetSupplyRequestAsync(int requestId);
    Task<List<SupplyRequestResponseDto>> SearchSupplyRequestsAsync(RequestFilterDto filter);
    Task<bool> ApplyOfficerDecisionAsync(int requestId, OfficerDecisionDto dto);
}
