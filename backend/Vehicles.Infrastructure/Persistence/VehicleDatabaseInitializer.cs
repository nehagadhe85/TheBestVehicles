using Microsoft.EntityFrameworkCore;
using Vehicles.Domain;

namespace Vehicles.Infrastructure.Persistence;

public static class VehicleDatabaseInitializer
{
    public static async Task InitializeAsync(VehicleDbContext dbContext, CancellationToken cancellationToken = default)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);
        if (await dbContext.Vehicles.AnyAsync(cancellationToken))
        {
            return;
        }

        var vehicles = new[]
        {
            new Vehicle(Guid.NewGuid(), "Porsche", "911 Carrera", "GTS", 2024, "Coupe", "Gasoline", 1200, 184900, VehicleStatus.Available, "https://images.unsplash.com/photo-1503376780353-7e6692767b70?auto=format&fit=crop&w=1200&q=85"),
            new Vehicle(Guid.NewGuid(), "Mercedes-Benz", "G-Class", "G 550", 2023, "SUV", "Gasoline", 6400, 159500, VehicleStatus.Reserved, "https://images.unsplash.com/photo-1519641471654-76ce0107ad1b?auto=format&fit=crop&w=1200&q=85"),
            new Vehicle(Guid.NewGuid(), "BMW", "M4", "Competition", 2024, "Coupe", "Gasoline", 2100, 96800, VehicleStatus.Available, "https://images.unsplash.com/photo-1555215695-3004980ad54e?auto=format&fit=crop&w=1200&q=85"),
            new Vehicle(Guid.NewGuid(), "Land Rover", "Defender 110", "X-Dynamic SE", 2023, "SUV", "Diesel", 8700, 82400, VehicleStatus.Available, "https://images.unsplash.com/photo-1519245659620-e859806a8d3b?auto=format&fit=crop&w=1200&q=85"),
            new Vehicle(Guid.NewGuid(), "Audi", "RS 6 Avant", "Performance", 2024, "Wagon", "Gasoline", 950, 131900, VehicleStatus.Sold, "https://images.unsplash.com/photo-1603584173870-7f23fdae1b7a?auto=format&fit=crop&w=1200&q=85"),
            new Vehicle(Guid.NewGuid(), "Tesla", "Model S", "Plaid", 2024, "Sedan", "Electric", 3200, 89990, VehicleStatus.Available, "https://images.unsplash.com/photo-1560958089-b8a1929cea89?auto=format&fit=crop&w=1200&q=85")
        };

        await dbContext.Vehicles.AddRangeAsync(vehicles, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}