using Microsoft.AspNetCore.Mvc;
using SupplierApi.Services;

namespace SupplierApi.Controllers;

// only for the other services
[ApiController]
[InternalOnly]
[Route("internal")]
public class InternalController : ControllerBase
{
    private readonly SupplierDataApi _data;

    public InternalController(SupplierDataApi data)
    {
        _data = data;
    }

    [HttpPost("quotations/search")]
    public async Task<ActionResult<List<QuotationResponseDto>>> SearchQuotations([FromBody] List<int> requestIds) =>
        Ok(await _data.GetQuotationsForRequestsAsync(requestIds));

    [HttpPost("requests/{id}/review-quotations")]
    public async Task<ActionResult<bool>> ReviewQuotations(int id, [FromBody] List<int> approvedIds)
    {
        await _data.ReviewQuotationsAsync(id, approvedIds);
        return Ok(true);
    }

    [HttpPost("orders")]
    public async Task<ActionResult<OrderResponseDto>> RegisterOrder([FromBody] DeliveryOrderCreateDto dto)
    {
        var order = await _data.RegisterConfirmedOrderAsync(dto);
        return order == null ? NotFound() : Ok(order);
    }

    [HttpPost("orders/search")]
    public async Task<ActionResult<List<OrderResponseDto>>> SearchOrders([FromBody] OrderFilterDto filter) =>
        Ok(await _data.GetDeliveryOrdersAsync(filter.Ids));

    [HttpGet("stats")]
    public async Task<ActionResult<SupplierStatsDto>> GetStats() => Ok(await _data.GetStatsAsync());
}
