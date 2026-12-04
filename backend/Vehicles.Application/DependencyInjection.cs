using Microsoft.Extensions.DependencyInjection;
using Vehicles.Application.Vehicles;

namespace Vehicles.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IVehicleService, VehicleService>();
        return services;
    }
}