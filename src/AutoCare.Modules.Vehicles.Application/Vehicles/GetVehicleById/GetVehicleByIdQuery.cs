using AutoCare.Modules.Vehicles.Application.Vehicles.Responses;
using MediatR;

namespace AutoCare.Modules.Vehicles.Application.Vehicles.GetVehicleById;

public sealed record GetVehicleByIdQuery(Guid VehicleId) : IRequest<VehicleResponse?>;