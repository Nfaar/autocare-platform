using AutoCare.Modules.Vehicles.Application.Vehicles.Responses;
using MediatR;

namespace AutoCare.Modules.Vehicles.Application.Vehicles.GetVehicleById;

internal sealed class GetVehicleByIdQueryHandler(
    IVehicleRepository vehicleRepository)
    : IRequestHandler<GetVehicleByIdQuery, VehicleResponse?>
{
    public async Task<VehicleResponse?> Handle(
        GetVehicleByIdQuery request,
        CancellationToken cancellationToken)
    {
        var vehicle = await vehicleRepository.GetByIdAsync(
            request.VehicleId,
            cancellationToken);

        if (vehicle is null)
        {
            return null;
        }

        return new VehicleResponse(
            vehicle.Id,
            vehicle.OwnerId,
            vehicle.Vin,
            vehicle.RegistrationNumber,
            vehicle.Make,
            vehicle.Model,
            vehicle.Year,
            vehicle.CreatedAtUtc);
    }
}