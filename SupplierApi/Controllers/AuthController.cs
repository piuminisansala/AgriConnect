using Microsoft.AspNetCore.Mvc;
namespace SupplierApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAccountService _accounts;
    public AuthController(IAccountService accounts)
    {
        _accounts = accounts;
    }
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
    {
        var result = await _accounts.LoginAsync(dto);
        if (result == null)
            return Unauthorized(new { message = "Invalid email, password or role, or the account is deactivated." });
        return Ok(result);
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto dto)
    {
        var result = await _accounts.RegisterAsync(dto);
        if (result == null)
            return BadRequest(new { message = "Username or email already exists." });
        return Ok(result);
    }
}
