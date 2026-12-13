# FarmerApi

This is the farmer service of AgriConnect.

It lets farmers create an account, ask for agricultural supplies, confirm orders and sell their harvest. It runs on its own and has its own database, `AgriConnect_Farmer`.

## What a farmer can do

- Register and log in
- Send a supply request (item, quantity, delivery location and preferred date)
- See the quotations suppliers sent for each request, cheapest first
- Confirm an order after an agriculture officer approves the request
- Check the delivery status of their orders
- Publish crop listings with a photo, mark them as sold or delete them

Anyone can see the crops that are still for sale, without logging in. Buyers contact the farmer by phone using the number on the listing.

## How it works with the other services

Each service has its own database, so FarmerApi cannot read the supplier or officer data directly. It talks to the other services over HTTP instead:

- It asks **SupplierApi** for the quotations and the delivery status, and tells it when a farmer confirms an order.
- **SupplierApi**, **OfficerApi** and **AdminApi** call FarmerApi's internal endpoints to read requests, save the officer's decision and manage farmer accounts.

The internal endpoints only work with the shared service key (`X-Service-Key`), so a normal user cannot call them.

If confirming an order fails on the supplier side (for example not enough stock, or SupplierApi is not running), FarmerApi removes the order again and the farmer can try once more.

## Folders

| Folder | What is inside |
|---|---|
| `Controllers` | The API endpoints |
| `Services` | The business logic (`FarmerService`) and the client that calls SupplierApi |
| `IServices` | Interfaces for the services |
| `Entities` | The database tables: `SupplyRequest`, `Order`, `CropListing` |
| `Data` | `FarmerDbContext` with the table relationships |
| `DTOs` | The classes sent to and from the API |
| `Migrations` | The EF Core migration that creates the database |
| `wwwroot/images/crops` | Crop photos |

The `User` class, the login code (`AuthService`) and the DTOs shared with the other services are in `AgriConnect.Shared`.

## Endpoints

| Method | URL | Who |
|---|---|---|
| POST | `/api/auth/register` | Anyone |
| POST | `/api/auth/login` | Anyone |
| GET | `/api/marketplace/crops` | Anyone |
| POST | `/api/farmer/requests` | Farmer |
| GET | `/api/farmer/requests` | Farmer |
| GET | `/api/farmer/requests/{id}` | Farmer |
| POST | `/api/farmer/requests/{id}/confirm` | Farmer |
| GET | `/api/farmer/orders` | Farmer |
| POST | `/api/farmer/crops` | Farmer |
| GET | `/api/farmer/crops` | Farmer |
| PATCH | `/api/farmer/crops/{id}/sold` | Farmer |
| POST | `/api/farmer/crops/{id}/image` | Farmer |
| DELETE | `/api/farmer/crops/{id}` | Farmer |
| GET, POST | `/api/internal/requests...` | Other services |
| GET, POST, PATCH | `/api/internal/users...` | AdminApi |

The farmer endpoints need the JWT token from login, sent as `Authorization: Bearer <token>`.

## How to run it

1. In `appsettings.json`, change `Password=CHANGE_ME` to your SQL Server password. Change `Server=` too if your SQL Server is not `localhost\SQLEXPRESS`.
2. Create the database from the migration:

   ```
   dotnet ef database update --project FarmerApi
   ```

3. Start the API:

   ```
   dotnet run --project FarmerApi
   ```

It runs on `http://localhost:5001`. The API documentation (Scalar) is at `http://localhost:5001/scalar/v1`.

A new database is empty, so register a farmer first. `FarmerApi.http` has some sample requests to try.

For quotations and delivery status, SupplierApi also needs to be running on port 5002.
