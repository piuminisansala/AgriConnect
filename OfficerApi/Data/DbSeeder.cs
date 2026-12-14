using Microsoft.EntityFrameworkCore;
using OfficerApi.Entities;
using AgriConnect.Shared.Entities;

namespace OfficerApi.Data;

public static class DbSeeder
{
    public static async Task InitializeAsync(OfficerDbContext context)
    {
        // Create the database and tables from the migrations
        await context.Database.MigrateAsync();

        if (await context.Users.AnyAsync())
            return;

        var password = BCrypt.Net.BCrypt.HashPassword("Pass@123");
        var users = new List<User>
        {
            new User { Username = "officer", Email = "officer@agriconnect.lk", PasswordHash = password, Role = "Officer", Region = "Western" },
            new User { Username = "officer2", Email = "officer2@agriconnect.lk", PasswordHash = password, Role = "Officer", Region = "Southern" }
        };

        var verifications = new List<Verification>
        {
            new Verification { SupplyRequestId = 3, OfficerId = 1, Decision = "Approved", ComplianceStatus = "Compliant", Remarks = "Suitable for vegetable plots." },
            new Verification { SupplyRequestId = 4, OfficerId = 1, Decision = "Approved", ComplianceStatus = "Compliant", Remarks = "Within the recommended amount." },
            new Verification { SupplyRequestId = 5, OfficerId = 1, Decision = "Approved", ComplianceStatus = "Compliant", Remarks = "Certified seeds. Recommended." },
            new Verification { SupplyRequestId = 7, OfficerId = 2, Decision = "Rejected", ComplianceStatus = "Non-compliant", Remarks = "Quantity is above the safe limit." }
        };

        var recommendations = new List<Recommendation>
        {
            new Recommendation { OfficerId = 1, Region = "Western", Title = "Paddy season", Content = "Prepare fields early and use certified seeds for the coming season." },
            new Recommendation { OfficerId = 1, Region = "Western", Title = "Fertilizer use", Content = "Apply urea in two parts, after light rain, to reduce losses." },
            new Recommendation { OfficerId = 2, Region = "Southern", Title = "Tea plantations", Content = "Check soil pH before applying tea fertilizer." }
        };

        // saving one row at a time keeps the ids as 1, 2, 3... (the other services' demo data uses these ids)
        foreach (var user in users)
        {
            context.Users.Add(user);
            await context.SaveChangesAsync();
        }

        foreach (var verification in verifications)
        {
            context.Verifications.Add(verification);
            await context.SaveChangesAsync();
        }

        foreach (var recommendation in recommendations)
        {
            context.Recommendations.Add(recommendation);
            await context.SaveChangesAsync();
        }
    }
}
