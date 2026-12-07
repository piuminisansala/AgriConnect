using Microsoft.EntityFrameworkCore;
using FarmerApi.Data;
using FarmerApi.DTOs;
using FarmerApi.Entities;
using FarmerApi.IServices;
using AgriConnect.Shared.DTOs;

namespace FarmerApi.Services;

public class FarmerService
{
    private readonly FarmerDbContext _context;
    private readonly ISupplierApiClient _supplierApi;
    private readonly IWebHostEnvironment _env;

    public FarmerService(FarmerDbContext context, ISupplierApiClient supplierApi, IWebHostEnvironment env)
    {
        _context = context;
        _supplierApi = supplierApi;
        _env = env;
    }
}
