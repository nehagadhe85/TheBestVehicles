namespace Vehicles.Domain;

public sealed class Vehicle
{
    private Vehicle()
    {
    }

    public Vehicle(
        Guid id,
        string make,
        string model,
        string trim,
        int year,
        string bodyStyle,
        string fuelType,
        int mileage,
        decimal price,
        VehicleStatus status,
        string imageUrl)
    {
        Id = id;
        Make = make;
        Model = model;
        Trim = trim;
        Year = year;
        BodyStyle = bodyStyle;
        FuelType = fuelType;
        Mileage = mileage;
        Price = price;
        Status = status;
        ImageUrl = imageUrl;
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public Guid Id { get; private set; }
    public string Make { get; private set; } = string.Empty;
    public string Model { get; private set; } = string.Empty;
    public string Trim { get; private set; } = string.Empty;
    public int Year { get; private set; }
    public string BodyStyle { get; private set; } = string.Empty;
    public string FuelType { get; private set; } = string.Empty;
    public int Mileage { get; private set; }
    public decimal Price { get; private set; }
    public VehicleStatus Status { get; private set; }
    public string ImageUrl { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public void Update(
        string make,
        string model,
        string trim,
        int year,
        string bodyStyle,
        string fuelType,
        int mileage,
        decimal price,
        VehicleStatus status,
        string imageUrl)
    {
        Make = make;
        Model = model;
        Trim = trim;
        Year = year;
        BodyStyle = bodyStyle;
        FuelType = fuelType;
        Mileage = mileage;
        Price = price;
        Status = status;
        ImageUrl = imageUrl;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}