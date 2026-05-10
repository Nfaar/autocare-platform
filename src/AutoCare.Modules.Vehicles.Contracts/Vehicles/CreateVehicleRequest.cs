namespace AutoCare.Modules.Vehicles.Contracts.Vehicles;

public sealed record CreateVehicleRequest(
    Guid OwnerId,
    string Vin,
    string RegistrationNumber,
    string Make,
    string Model,
    int Year);