using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BeautySalonDB.Repositories;

public sealed class ServiceRepository(ApplicationConfig dbContext)
    : GenericRepository<Service>(dbContext), IServiceRepository
{
    public async Task<IReadOnlyList<Service>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Services
            .AsNoTracking()
            .Where(service => service.IsActive)
            .OrderBy(service => service.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Service>> GetTrackedActiveAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Services
            .Where(service => service.IsActive)
            .OrderBy(service => service.Name)
            .ToListAsync(cancellationToken);
    }
}
