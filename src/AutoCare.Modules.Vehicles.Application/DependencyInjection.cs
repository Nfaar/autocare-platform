using Microsoft.Extensions.DependencyInjection;

namespace AutoCare.Modules.Vehicles.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddVehiclesApplication(this IServiceCollection services)
    {
        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
        });

        return services;
    }
}