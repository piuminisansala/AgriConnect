using Microsoft.AspNetCore.Mvc;

namespace SupplierApi.Controllers;

[ApiController]
[InternalOnly]
[Route("internal/users")]
public class InternalUsersController : ControllerBase
{
    private readonly IAccountService _accounts;

    public InternalUsersController(IAccountService accounts)
    {
        _accounts = accounts;
    }

    [HttpGet]
    public async Task<ActionResult<List<UserResponseDto>>> GetAll() => Ok(await _accounts.GetAllAsync());

    [HttpPost]
    public async Task<ActionResult<UserResponseDto>> Create([FromBody] RegisterDto dto)
    {
        var user = await _accounts.CreateAsync(dto);
        return user == null ? Conflict() : Ok(user);
    }

    [HttpPatch("{id}/status")]
    public async Task<ActionResult<UserResponseDto>> UpdateStatus(int id, [FromBody] UpdateUserStatusDto dto)
    {
        var user = await _accounts.UpdateStatusAsync(id, dto.IsActive);
        return user == null ? NotFound() : Ok(user);
    }
}
