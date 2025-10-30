using FarmRegistryApp.Shared.Model;
using Microsoft.EntityFrameworkCore;

namespace FarmRegistryApp.API;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Farm> Farms { get; set; }
    public DbSet<Farmer> Farmers { get; set; }
    public DbSet <User> Users { get; set; }
}
