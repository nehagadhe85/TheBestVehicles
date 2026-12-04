using Vehicles.Domain;

namespace Vehicles.Application.Vehicles;

public sealed class VehicleService(IVehicleRepository repository) : IVehicleService
{
    public async Task<IReadOnlyList<VehicleResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var vehicles = await repository.ListAsync(cancellationToken);
        return vehicles.Select(ToResponse).ToArray();
    }

    public async Task<VehicleResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var vehicle = await repository.GetByIdAsync(id, cancellationToken);
        return vehicle is null ? null : ToResponse(vehicle);
    }

    public async Task<VehicleResponse> CreateAsync(VehicleInput input, CancellationToken cancellationToken)
    {
        var vehicle = new Vehicle(
            Guid.NewGuid(), input.Make.Trim(), input.Model.Trim(), input.Trim.Trim(), input.Year,
            input.BodyStyle.Trim(), input.FuelType.Trim(), input.Mileage, input.Price,
            Enum.Parse<VehicleStatus>(input.Status), input.ImageUrl.Trim());

        await repository.AddAsync(vehicle, cancellationToken);
        return ToResponse(vehicle);
    }

    public async Task<VehicleResponse?> UpdateAsync(Guid id, VehicleInput input, CancellationToken cancellationToken)
    {
        var vehicle = await repository.GetByIdAsync(id, cancellationToken);
        if (vehicle is null)
        {
            return null;
        }

        vehicle.Update(
            input.Make.Trim(), input.Model.Trim(), input.Trim.Trim(), input.Year,
            input.BodyStyle.Trim(), input.FuelType.Trim(), input.Mileage, input.Price,
            Enum.Parse<VehicleStatus>(input.Status), input.ImageUrl.Trim());
        await repository.SaveChangesAsync(cancellationToken);
        return ToResponse(vehicle);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var vehicle = await repository.GetByIdAsync(id, cancellationToken);
        if (vehicle is null)
        {
            return false;
        }

        repository.Remove(vehicle);
        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static VehicleResponse ToResponse(Vehicle vehicle) => new(
        vehicle.Id, vehicle.Make, vehicle.Model, vehicle.Trim, vehicle.Year, vehicle.BodyStyle,
        vehicle.FuelType, vehicle.Mileage, vehicle.Price, vehicle.Status.ToString(), vehicle.ImageUrl,
        vehicle.CreatedAtUtc, vehicle.UpdatedAtUtc);
}