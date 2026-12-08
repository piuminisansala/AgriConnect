using Microsoft.EntityFrameworkCore;
using AgriConnect.Shared.Entities;

namespace AdminApi.Data;

public static class DbSeeder
{
    public static async Task InitializeAsync(AdminDbContext context)
    {
        // Create the database and tables from the migrations
        await context.Database.MigrateAsync();

        if (await context.Users.AnyAsync())
            return;

        var admin = new User
        {
            Username = "admin",
            Email = "admin@agriconnect.lk",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Pass@123"),
            Role = "Admin"
        };

        context.Users.Add(admin);
        await context.SaveChangesAsync();
    }
}
