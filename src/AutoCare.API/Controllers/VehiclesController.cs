using AutoCare.Modules.Vehicles.Application.Vehicles.CreateVehicle;
using AutoCare.Modules.Vehicles.Application.Vehicles.GetAllVehicles;
using AutoCare.Modules.Vehicles.Application.Vehicles.GetVehicleById;
using AutoCare.Modules.Vehicles.Contracts.Vehicles;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AutoCare.API.Controllers;

[ApiController]
[Route("api/vehicles")]
public sealed class VehiclesController(ISender sender) : ControllerBase
{
    [HttpGet("{vehicleId:guid}")]
    public async Task<IActionResult> GetVehicleById(
        Guid vehicleId,
        CancellationToken cancellationToken)
    {
        var query = new GetVehicleByIdQuery(vehicleId);

        var vehicle = await sender.Send(query, cancellationToken);

        if (vehicle is null)
        {
            return NotFound();
        }

        return Ok(vehicle);
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllVehicles(CancellationToken cancellationToken)
    {
        var query = new GetAllVehiclesQuery();

        var allVehicles = await sender.Send(query, cancellationToken);

        if (!allVehicles.Any())
            return NotFound("No vehicles were found");

        return Ok(allVehicles);

    }

[HttpPost]
    public async Task<IActionResult> CreateVehicle(
        CreateVehicleRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateVehicleCommand(
            request.OwnerId,
            request.Vin,
            request.RegistrationNumber,
            request.Make,
            request.Model,
            request.Year);

        var vehicleId = await sender.Send(command, cancellationToken);

        return Created($"/api/vehicles/{vehicleId}", new { VehicleId = vehicleId });
    }
}