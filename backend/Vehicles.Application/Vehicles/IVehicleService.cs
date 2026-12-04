namespace Vehicles.Application.Vehicles;

public interface IVehicleService
{
    Task<IReadOnlyList<VehicleResponse>> ListAsync(CancellationToken cancellationToken);
    Task<VehicleResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<VehicleResponse> CreateAsync(VehicleInput input, CancellationToken cancellationToken);
    Task<VehicleResponse?> UpdateAsync(Guid id, VehicleInput input, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}