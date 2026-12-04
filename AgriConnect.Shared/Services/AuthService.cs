using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using AgriConnect.Shared.DTOs;
using AgriConnect.Shared.Entities;
using AgriConnect.Shared.IServices;

namespace AgriConnect.Shared.Services;

// Used by all four APIs.
// Each API gives it its own database (DbContext) and its own role (UserRole in appsettings.json),
// so a farmer is saved in the farmer database, a supplier in the supplier database, and so on.
public class AuthService : IAuthService
{
    private readonly DbContext _context;
    private readonly IConfiguration _config;

    public AuthService(DbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
    {
        var user = await AddUserAsync(dto);

        if (user == null)
            return null;

        var token = GenerateJwtToken(user);

        return new AuthResponseDto
        {
            Token = token,
            ExpiresIn = _config.GetValue<int>("JwtSettings:ExpiryMinutes"),
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role
        };
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var user = await _context.Set<User>().FirstOrDefaultAsync(u => u.Email == dto.Email);

        // deactivated accounts can't log in
        if (user == null || !user.IsActive || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return null;

        var token = GenerateJwtToken(user);

        return new AuthResponseDto
        {
            Token = token,
            ExpiresIn = _config.GetValue<int>("JwtSettings:ExpiryMinutes"),
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role
        };
    }

    public async Task<List<UserResponseDto>> GetAllUsersAsync()
    {
        var users = await _context.Set<User>()
            .OrderBy(u => u.Username)
            .ToListAsync();

        var responseList = new List<UserResponseDto>();

        foreach (var user in users)
        {
            responseList.Add(MapToUserResponseDto(user));
        }

        return responseList;
    }

    public async Task<UserResponseDto?> CreateUserAsync(RegisterDto dto)
    {
        var user = await AddUserAsync(dto);

        if (user == null)
            return null;

        return MapToUserResponseDto(user);
    }

    public async Task<UserResponseDto?> UpdateUserStatusAsync(int userId, UpdateUserStatusDto dto)
    {
        var user = await _context.Set<User>().FindAsync(userId);

        if (user == null)
            return null;

        user.IsActive = dto.IsActive;
        await _context.SaveChangesAsync();

        return MapToUserResponseDto(user);
    }

    // the role comes from appsettings.json, e.g. "UserRole": "Farmer" in FarmerApi
    private async Task<User?> AddUserAsync(RegisterDto dto)
    {
        if (await _context.Set<User>().AnyAsync(u => u.Username == dto.Username || u.Email == dto.Email))
            return null;

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = passwordHash,
            Role = _config["UserRole"]!,
            Region = dto.Region
        };

        _context.Set<User>().Add(user);
        await _context.SaveChangesAsync();

        return user;
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _config.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"];
        var issuer = jwtSettings["Issuer"];
        var audience = jwtSettings["Audience"];
        var expiryMinutes = jwtSettings.GetValue<int>("ExpiryMinutes");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("region", user.Region ?? "")
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private UserResponseDto MapToUserResponseDto(User user)
    {
        return new UserResponseDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            Region = user.Region,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };
    }
}
