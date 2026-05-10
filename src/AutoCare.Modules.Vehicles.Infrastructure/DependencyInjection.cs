using AutoCare.Modules.Vehicles.Infrastructure.Persistence;
using AutoCare.Modules.Vehicles.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AutoCare.Modules.Vehicles.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddVehiclesInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<VehiclesDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("AutoCareDatabase"));
        });

        services.AddScoped<IVehicleRepository, VehicleRepository>();

        return services;
    }
}