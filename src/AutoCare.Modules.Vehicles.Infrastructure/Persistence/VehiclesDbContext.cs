using AutoCare.Modules.Vehicles.Application.Vehicles;
using AutoCare.Modules.Vehicles.Domain.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace AutoCare.Modules.Vehicles.Infrastructure.Persistence;

public class VehiclesDbContext : DbContext
{
    public VehiclesDbContext(DbContextOptions<VehiclesDbContext> options)
        : base(options)
    {
    }

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VehiclesDbContext).Assembly);
    }
}