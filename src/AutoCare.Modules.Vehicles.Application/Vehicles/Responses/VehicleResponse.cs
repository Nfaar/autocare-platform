namespace AutoCare.Modules.Vehicles.Application.Vehicles.Responses;

public sealed record VehicleResponse(
    Guid Id,
    Guid OwnerId,
    string Vin,
    string RegistrationNumber,
    string Make,
    string Model,
    int Year,
    DateTime CreatedAtUtc);