using AutoCare.Modules.Vehicles.Application.Vehicles.Responses;
using MediatR;

namespace AutoCare.Modules.Vehicles.Application.Vehicles.GetAllVehicles;

public sealed record GetAllVehiclesQuery : IRequest<IEnumerable<VehicleResponse>>;
