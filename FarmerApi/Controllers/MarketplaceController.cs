using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FarmerApi.DTOs;
using FarmerApi.IServices;

namespace FarmerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class MarketplaceController : ControllerBase
{
    private readonly IFarmerService _farmerService;

    public MarketplaceController(IFarmerService farmerService)
    {
        _farmerService = farmerService;
    }

    // buyers don't have accounts so this is public
    [HttpGet("crops")]
    public async Task<ActionResult<List<CropListingResponseDto>>> GetAvailableCrops()
    {
        var crops = await _farmerService.GetAvailableCropListingsAsync();
        return Ok(crops);
    }
}
