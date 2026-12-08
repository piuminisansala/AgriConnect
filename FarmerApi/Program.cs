using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using FarmerApi.Data;
using FarmerApi.IServices;
using FarmerApi.Services;
using AgriConnect.Shared.IServices;
using AgriConnect.Shared.Services;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<FarmerDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("FarmerDb")));

// JWT Authentication (same JwtSettings in all four APIs, so one token works everywhere)
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"]!;

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// Dependency Injection
// the shared AuthService (AgriConnect.Shared) uses this API's database for the Users table
builder.Services.AddScoped<DbContext, FarmerDbContext>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IFarmerService, FarmerService>();

// HTTP client for calling SupplierApi
builder.Services.AddHttpClient<ISupplierApiClient, SupplierApiClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:SupplierApi"]!);
    client.DefaultRequestHeaders.Add("X-Service-Key", builder.Configuration["ServiceKey"]);
    // 5 sec timeout so a stopped service doesn't hang the request
    client.Timeout = TimeSpan.FromSeconds(5);
});

// Controllers
builder.Services.AddControllers();

// Scalar API Documentation (.NET 10 built-in OpenAPI)
builder.Services.AddOpenApi();

// CORS (only the client website is allowed)
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()!;

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClient", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Crop photos in wwwroot
app.UseStaticFiles();

app.UseCors("AllowClient");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
