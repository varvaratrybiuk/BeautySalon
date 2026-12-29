using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BeautySalonDB.Repositories;

public sealed class SalonLocationRepository(ApplicationConfig dbContext)
    : GenericRepository<SalonLocation>(dbContext), ISalonLocationRepository
{
    public async Task<IReadOnlyList<SalonLocation>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.SalonLocations
            .AsNoTracking()
            .Include(location => location.Schedules)
            .Where(location => location.IsActive)
            .OrderBy(location => location.City)
            .ThenBy(location => location.StreetName)
            .ToListAsync(cancellationToken);
    }
}
