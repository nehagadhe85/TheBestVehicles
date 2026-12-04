using Microsoft.AspNetCore.Mvc;
using Vehicles.Application.Vehicles;

namespace Vehicles.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class VehiclesController(IVehicleService vehicleService) : ControllerBase
{
    /// <summary>Returns the complete vehicle inventory.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<VehicleResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<VehicleResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await vehicleService.ListAsync(cancellationToken));

    /// <summary>Returns one vehicle by its identifier.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<VehicleResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VehicleResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var vehicle = await vehicleService.GetByIdAsync(id, cancellationToken);
        return vehicle is null ? NotFound() : Ok(vehicle);
    }

    /// <summary>Adds a vehicle to the inventory.</summary>
    [HttpPost]
    [ProducesResponseType<VehicleResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<VehicleResponse>> Create(VehicleInput input, CancellationToken cancellationToken)
    {
        var vehicle = await vehicleService.CreateAsync(input, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = vehicle.Id }, vehicle);
    }

    /// <summary>Replaces all editable details for a vehicle.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType<VehicleResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VehicleResponse>> Update(Guid id, VehicleInput input, CancellationToken cancellationToken)
    {
        var vehicle = await vehicleService.UpdateAsync(id, input, cancellationToken);
        return vehicle is null ? NotFound() : Ok(vehicle);
    }

    /// <summary>Removes a vehicle from the inventory.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await vehicleService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}