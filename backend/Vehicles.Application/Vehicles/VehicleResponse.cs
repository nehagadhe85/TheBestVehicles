namespace Vehicles.Application.Vehicles;

public sealed record VehicleResponse(
    Guid Id,
    string Make,
    string Model,
    string Trim,
    int Year,
    string BodyStyle,
    string FuelType,
    int Mileage,
    decimal Price,
    string Status,
    string ImageUrl,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);