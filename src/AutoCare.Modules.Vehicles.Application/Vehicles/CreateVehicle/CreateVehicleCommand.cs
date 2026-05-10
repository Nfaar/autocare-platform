using MediatR;

namespace AutoCare.Modules.Vehicles.Application.Vehicles.CreateVehicle;

public sealed record CreateVehicleCommand(
    Guid OwnerId,
    string Vin,
    string RegistrationNumber,
    string Make,
    string Model,
    int Year) : IRequest<Guid>;
