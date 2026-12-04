using System.ComponentModel.DataAnnotations;

namespace Vehicles.Application.Vehicles;

public class VehicleInput
{
    [Required, StringLength(60, MinimumLength = 1)]
    public string Make { get; init; } = string.Empty;

    [Required, StringLength(60, MinimumLength = 1)]
    public string Model { get; init; } = string.Empty;

    [Required, StringLength(60)]
    public string Trim { get; init; } = string.Empty;

    [Range(1950, 2100)]
    public int Year { get; init; }

    [Required, StringLength(40)]
    public string BodyStyle { get; init; } = string.Empty;

    [Required, StringLength(40)]
    public string FuelType { get; init; } = string.Empty;

    [Range(0, 2_000_000)]
    public int Mileage { get; init; }

    [Range(typeof(decimal), "0.01", "10000000")]
    public decimal Price { get; init; }

    [Required, RegularExpression("^(Available|Reserved|Sold)$")]
    public string Status { get; init; } = "Available";

    [Required, Url, StringLength(500)]
    public string ImageUrl { get; init; } = string.Empty;
}