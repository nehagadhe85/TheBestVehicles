using Vehicles.Domain;

namespace Vehicles.Application.Vehicles;

public interface IVehicleRepository
{
    Task<IReadOnlyList<Vehicle>> ListAsync(CancellationToken cancellationToken);
    Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(Vehicle vehicle, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
    void Remove(Vehicle vehicle);
}