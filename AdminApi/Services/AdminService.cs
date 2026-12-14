using AdminApi.DTOs;
using AdminApi.IServices;
using AgriConnect.Shared.DTOs;
using AgriConnect.Shared.IServices;

namespace AdminApi.Services;

public class AdminService : IAdminService
{
    private readonly IAuthService _authService;
    private readonly IUserApiClient _userApi;
    private readonly IFarmerApiClient _farmerApi;
    private readonly ISupplierApiClient _supplierApi;

    public AdminService(IAuthService authService, IUserApiClient userApi, IFarmerApiClient farmerApi, ISupplierApiClient supplierApi)
    {
        _authService = authService;
        _userApi = userApi;
        _farmerApi = farmerApi;
        _supplierApi = supplierApi;
    }

    // admins are in our database, the other users come from their own service
    public async Task<List<UserResponseDto>> GetAllUsersAsync()
    {
        var users = await _authService.GetAllUsersAsync();

        users.AddRange(await _userApi.GetUsersAsync("Farmer"));
        users.AddRange(await _userApi.GetUsersAsync("Supplier"));
        users.AddRange(await _userApi.GetUsersAsync("Officer"));

        return users.OrderBy(u => u.Role).ThenBy(u => u.Username).ToList();
    }

    public async Task<UserResponseDto?> CreateUserAsync(CreateUserDto dto)
    {
        var registerDto = new RegisterDto
        {
            Username = dto.Username,
            Email = dto.Email,
            Password = dto.Password,
            Region = dto.Region
        };

        if (dto.Role == "Admin")
            return await _authService.CreateUserAsync(registerDto);

        if (dto.Role == "Farmer" || dto.Role == "Supplier" || dto.Role == "Officer")
            return await _userApi.CreateUserAsync(dto.Role, registerDto);

        // unknown role
        return null;
    }

    // ids repeat in each database, so the role says which service the user is in
    public async Task<UserResponseDto?> UpdateUserStatusAsync(string role, int userId, UpdateUserStatusDto dto, int adminId)
    {
        if (role == "Admin")
        {
            // can't deactivate yourself
            if (userId == adminId)
                return null;

            return await _authService.UpdateUserStatusAsync(userId, dto);
        }

        if (role == "Farmer" || role == "Supplier" || role == "Officer")
            return await _userApi.UpdateUserStatusAsync(role, userId, dto);

        // unknown role
        return null;
    }

    public async Task<List<OrderResponseDto>> GetAllOrdersAsync()
    {
        return await _supplierApi.GetAllDeliveryOrdersAsync();
    }

    public async Task<List<SupplyRequestResponseDto>> GetAllRequestsAsync()
    {
        var requests = await _farmerApi.GetAllSupplyRequestsAsync();

        // quotations are in the supplier database
        var requestIds = new List<int>();
        foreach (var request in requests)
        {
            requestIds.Add(request.Id);
        }

        var quotations = await _supplierApi.GetQuotationsForRequestsAsync(requestIds);

        foreach (var request in requests)
        {
            request.Quotations = new List<QuotationResponseDto>();

            foreach (var quotation in quotations)
            {
                if (quotation.SupplyRequestId == request.Id)
                    request.Quotations.Add(quotation);
            }
        }

        return requests;
    }

    // counts everything from the same lists the admin dashboard already shows
    public async Task<AnalyticsDto> GetAnalyticsAsync()
    {
        var users = await GetAllUsersAsync();
        var requests = await GetAllRequestsAsync();
        var orders = await GetAllOrdersAsync();
        var crops = await _farmerApi.GetAvailableCropListingsAsync();

        var analytics = new AnalyticsDto
        {
            TotalUsers = users.Count,
            TotalSupplyRequests = requests.Count,
            TotalOrders = orders.Count,
            AvailableCropListings = crops.Count
        };

        // count the users in each role
        foreach (var user in users)
        {
            if (user.Role == "Farmer")
                analytics.Farmers++;
            else if (user.Role == "Supplier")
                analytics.Suppliers++;
            else if (user.Role == "Officer")
                analytics.Officers++;
            else if (user.Role == "Admin")
                analytics.Admins++;
        }

        // count the requests in each status, and their quotations
        foreach (var request in requests)
        {
            if (request.Status == "Pending")
                analytics.PendingRequests++;
            else if (request.Status == "Approved" || request.Status == "Confirmed")
                analytics.ApprovedRequests++;
            else if (request.Status == "Rejected")
                analytics.RejectedRequests++;

            if (request.Quotations != null)
                analytics.TotalQuotations += request.Quotations.Count;
        }

        // order value and delivered orders
        foreach (var order in orders)
        {
            analytics.TotalOrderValue += order.TotalPrice;

            if (order.DeliveryStatus == "Delivered")
                analytics.DeliveredOrders++;
        }

        return analytics;
    }
}

