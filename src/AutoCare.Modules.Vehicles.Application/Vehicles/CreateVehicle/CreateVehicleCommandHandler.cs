using AutoCare.Modules.Vehicles.Domain.Vehicles;
using MediatR;

namespace AutoCare.Modules.Vehicles.Application.Vehicles.CreateVehicle;

internal sealed class CreateVehicleCommandHandler(IVehicleRepository vehicleRepository) : IRequestHandler<CreateVehicleCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateVehicleCommand request,
        CancellationToken cancellationToken)
    {
        var vehicle = Vehicle.Create(
            request.OwnerId,
            request.Vin,
            request.RegistrationNumber,
            request.Make,
            request.Model,
            request.Year);

        await vehicleRepository.AddAsync(vehicle, cancellationToken);

        return vehicle.Id;
    }
}
