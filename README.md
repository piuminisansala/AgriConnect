# AgriConnect
ASP.NET Core Web API and web portal connecting farmers, agricultural suppliers, officers, and administrators to manage crop listings, supply requests, quotations, deliveries, and verifications.

## What each user can do
- **Farmer:** ask for supplies, confirm orders and sell crops
- **Supplier:** manage stock, send quotations and update deliveries
- **Officer:** approve or reject requests and give advice
- **Admin:** manage users and view reports

## Projects
| Project | What it is | Port |
|---|---|---|
| AgriConnect.Client | Website | 5000 |
| FarmerApi | Farmer service | 5001 |
| SupplierApi | Supplier service | 5002 |
| OfficerApi | Officer service | 5003 |
| AdminApi | Admin service | 5004 |
| AgriConnect.Shared | Shared login code | - |

Each service has its own database.

## Built with
.NET 10, ASP.NET Core Web API, Entity Framework Core, SQL Server, JWT, HTML, CSS and JavaScript

## How to run
1. In each API's `appsettings.json`, set your connection string, JWT key and service key. The keys must be the same in all services.
2. Create the databases:
   `dotnet ef database update --project FarmerApi`
   Do the same for SupplierApi, OfficerApi and AdminApi.
3. Start each project in its own terminal:
   `dotnet run --project FarmerApi`
   Do the same for the other APIs and AgriConnect.Client.
4. Open http://localhost:5000
