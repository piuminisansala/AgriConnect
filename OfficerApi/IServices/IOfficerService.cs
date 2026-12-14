using OfficerApi.DTOs;
using AgriConnect.Shared.DTOs;

namespace OfficerApi.IServices;

public interface IOfficerService
{
    Task<List<SupplyRequestResponseDto>> GetPendingRequestsAsync(int officerId);
    Task<List<SupplyRequestResponseDto>> GetAllRequestsAsync(int officerId);
    Task<List<SupplyRequestResponseDto>> GetReviewedRequestsAsync(int officerId);
    Task<SupplyRequestResponseDto?> VerifyRequestAsync(int requestId, VerifyRequestDto dto, int officerId);
    Task<List<RecommendationResponseDto>> GetRecommendationsAsync(string region);
    Task<RecommendationResponseDto?> CreateRecommendationAsync(RecommendationCreateDto dto, int officerId);
}
