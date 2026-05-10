using AutoCare.Modules.Vehicles.Domain.Vehicles;

public interface IVehicleRepository
{
    Task AddAsync(Vehicle vehicle, CancellationToken cancellationToken);

    Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Vehicle>> GetAllAsync(CancellationToken cancellationToken);
}