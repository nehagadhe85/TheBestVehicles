using Microsoft.EntityFrameworkCore;
using Vehicles.Application.Vehicles;
using Vehicles.Domain;

namespace Vehicles.Infrastructure.Persistence;

public sealed class VehicleRepository(VehicleDbContext dbContext) : IVehicleRepository
{
    public async Task<IReadOnlyList<Vehicle>> ListAsync(CancellationToken cancellationToken) =>
        await dbContext.Vehicles.OrderByDescending(vehicle => vehicle.CreatedAtUtc).ToListAsync(cancellationToken);

    public Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Vehicles.FirstOrDefaultAsync(vehicle => vehicle.Id == id, cancellationToken);

    public async Task AddAsync(Vehicle vehicle, CancellationToken cancellationToken)
    {
        await dbContext.Vehicles.AddAsync(vehicle, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);

    public void Remove(Vehicle vehicle) => dbContext.Vehicles.Remove(vehicle);
}