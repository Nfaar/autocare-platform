using AutoCare.Modules.Vehicles.Application.Vehicles.Responses;
using MediatR;

namespace AutoCare.Modules.Vehicles.Application.Vehicles.GetAllVehicles;

internal sealed class GetAllVehiclesQueryHandler(IVehicleRepository vehicleRepository)
    : IRequestHandler<GetAllVehiclesQuery, IEnumerable<VehicleResponse>>
{
    public async Task<IEnumerable<VehicleResponse>> Handle(
        GetAllVehiclesQuery request,
        CancellationToken cancellationToken)
    {
        var vehicles = await vehicleRepository.GetAllAsync(cancellationToken);
        return vehicles.Select(vehicle => new VehicleResponse(
            vehicle.Id,
            vehicle.OwnerId,
            vehicle.Vin,
            vehicle.RegistrationNumber,
            vehicle.Make,
            vehicle.Model,
            vehicle.Year,
            vehicle.CreatedAtUtc));
    }
}
