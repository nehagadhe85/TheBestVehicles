using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Vehicles.Application.Vehicles;
using Vehicles.Infrastructure.Persistence;

namespace Vehicles.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Vehicles")
            ?? throw new InvalidOperationException("Connection string 'Vehicles' is required.");

        services.AddDbContext<VehicleDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IVehicleRepository, VehicleRepository>();
        return services;
    }
}