using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FarmerApi.DTOs;
using FarmerApi.IServices;
using AgriConnect.Shared.DTOs;

namespace FarmerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Farmer")]
public class FarmerController : ControllerBase
{
    private readonly IFarmerService _farmerService;
    private static readonly string[] ImageTypes = { ".jpg", ".jpeg", ".png", ".webp" };
    private const int MaxImageSize = 2 * 1024 * 1024; // 2 MB

    public FarmerController(IFarmerService farmerService)
    {
        _farmerService = farmerService;
    }

    [HttpPost("requests")]
    public async Task<ActionResult<SupplyRequestResponseDto>> CreateSupplyRequest([FromBody] SupplyRequestCreateDto dto)
    {
        var farmerId = GetCurrentUserId();
        var request = await _farmerService.CreateSupplyRequestAsync(dto, farmerId);

        if (request == null)
            return BadRequest(new { message = "The preferred date cannot be in the past." });

        return CreatedAtAction(nameof(GetSupplyRequestById), new { id = request.Id }, request);
    }

    [HttpGet("requests")]
    public async Task<ActionResult<List<SupplyRequestResponseDto>>> GetMySupplyRequests()
    {
        var farmerId = GetCurrentUserId();
        var requests = await _farmerService.GetMySupplyRequestsAsync(farmerId);
        return Ok(requests);
    }

    [HttpGet("requests/{id}")]
    public async Task<ActionResult<SupplyRequestResponseDto>> GetSupplyRequestById(int id)
    {
        var farmerId = GetCurrentUserId();
        var request = await _farmerService.GetSupplyRequestByIdAsync(id, farmerId);

        if (request == null)
            return NotFound(new { message = "Supply request not found." });

        return Ok(request);
    }

    // the farmer picks one of the quotations the officer approved
    [HttpPost("requests/{id}/confirm")]
    public async Task<ActionResult<OrderResponseDto>> ConfirmOrder(int id, [FromBody] ConfirmOrderDto dto)
    {
        var farmerId = GetCurrentUserId();
        var order = await _farmerService.ConfirmOrderAsync(id, dto.QuotationId, farmerId);

        if (order == null)
            return BadRequest(new { message = "Failed to confirm order. The request must be approved by an officer, the quotation must be one the officer approved, and the supplier must still have enough stock." });

        return Ok(order);
    }

    [HttpGet("orders")]
    public async Task<ActionResult<List<OrderResponseDto>>> GetMyOrders()
    {
        var farmerId = GetCurrentUserId();
        var orders = await _farmerService.GetMyOrdersAsync(farmerId);
        return Ok(orders);
    }

    [HttpPost("crops")]
    public async Task<ActionResult<CropListingResponseDto>> CreateCropListing([FromBody] CropListingCreateDto dto)
    {
        var farmerId = GetCurrentUserId();
        var crop = await _farmerService.CreateCropListingAsync(dto, farmerId);

        if (crop == null)
            return BadRequest(new { message = "Failed to create crop listing." });

        return Ok(crop);
    }

    [HttpGet("crops")]
    public async Task<ActionResult<List<CropListingResponseDto>>> GetMyCropListings()
    {
        var farmerId = GetCurrentUserId();
        var crops = await _farmerService.GetMyCropListingsAsync(farmerId);
        return Ok(crops);
    }

    [HttpPatch("crops/{id}/sold")]
    public async Task<ActionResult<CropListingResponseDto>> MarkCropSold(int id)
    {
        var farmerId = GetCurrentUserId();
        var crop = await _farmerService.MarkCropSoldAsync(id, farmerId);

        if (crop == null)
            return NotFound(new { message = "Crop listing not found or no permission." });

        return Ok(crop);
    }

    // form upload, not json
    [HttpPost("crops/{id}/image")]
    public async Task<ActionResult<CropListingResponseDto>> UploadCropImage(int id, IFormFile image)
    {
        var extension = Path.GetExtension(image.FileName).ToLower();

        if (!ImageTypes.Contains(extension))
            return BadRequest(new { message = "Only JPG, PNG or WEBP images are allowed." });

        if (image.Length > MaxImageSize)
            return BadRequest(new { message = "The image must be smaller than 2 MB." });

        var farmerId = GetCurrentUserId();
        var crop = await _farmerService.UpdateCropImageAsync(id, farmerId, image);

        if (crop == null)
            return NotFound(new { message = "Crop listing not found or no permission." });

        return Ok(crop);
    }

    [HttpDelete("crops/{id}")]
    public async Task<IActionResult> DeleteCropListing(int id)
    {
        var farmerId = GetCurrentUserId();
        var success = await _farmerService.DeleteCropListingAsync(id, farmerId);

        if (!success)
            return NotFound(new { message = "Crop listing not found or no permission." });

        return NoContent();
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            throw new UnauthorizedAccessException("User ID not found in token.");

        return int.Parse(userIdClaim.Value);
    }
}
