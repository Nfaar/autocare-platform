using AutoCare.Modules.Vehicles.Domain.Vehicles;
using AutoCare.Modules.Vehicles.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AutoCare.Modules.Vehicles.Infrastructure.Repositories;

public class VehicleRepository : IVehicleRepository
{
    private readonly VehiclesDbContext _dbContext;

    public VehicleRepository(VehiclesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Vehicle vehicle, CancellationToken cancellationToken)
    {
        await _dbContext.Vehicles.AddAsync(vehicle, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _dbContext.Vehicles
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Vehicle>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Vehicles
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}