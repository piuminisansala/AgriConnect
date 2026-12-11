
using System.Security.Claims;
using System.Text;
using AdminApi.Data;
using AdminApi.IServices;
using AdminApi.Services;
using AgriConnect.Shared.IServices;
using AgriConnect.Shared.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AdminDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("AdminDb")));

builder.Services.AddScoped<DbContext>(provider =>
    provider.GetRequiredService<AdminDbContext>());

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAdminService, AdminService>();

builder.Services.AddHttpClient<IFarmerApiClient, FarmerApiClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Services:FarmerApi"]
        ?? throw new InvalidOperationException("FarmerApi URL is missing."));
    client.Timeout = TimeSpan.FromSeconds(15);
});

builder.Services.AddHttpClient<ISupplierApiClient, SupplierApiClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Services:SupplierApi"]
        ?? throw new InvalidOperationException("SupplierApi URL is missing."));
    client.Timeout = TimeSpan.FromSeconds(15);
});

builder.Services.AddHttpClient<IUserApiClient, UserApiClient>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(15);
});

var jwtSettings = builder.Configuration.GetSection("JwtSettings");

var secretKey = jwtSettings["SecretKey"]
    ?? throw new InvalidOperationException("JWT SecretKey is missing.");

if (Encoding.UTF8.GetByteCount(secretKey) < 32)
{
    throw new InvalidOperationException(
        "JWT SecretKey must be at least 32 bytes long.");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey)),
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.Name
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
