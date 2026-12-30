using BeautySalonDB.Enum;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BeautySalonDB.Repositories;

public sealed class SalonWorkerRepository(ApplicationConfig dbContext)
    : GenericRepository<SalonWorker>(dbContext), ISalonWorkerRepository
{
    public async Task<IReadOnlyList<SalonWorker>> GetActiveBySalonAsync(
        int salonId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.SalonWorkers
            .AsNoTracking()
            .Where(worker =>
                worker.IsActive &&
                worker.Role == UserRole.Worker &&
                worker.SalonId == salonId)
            .OrderBy(worker => worker.LastName)
            .ThenBy(worker => worker.FirstName)
            .ToListAsync(cancellationToken);
    }
}
