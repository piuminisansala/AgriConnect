using Microsoft.EntityFrameworkCore;
using AgriConnect.Shared.Entities;

namespace AdminApi.Data;

public class AdminDbContext(DbContextOptions<AdminDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
}