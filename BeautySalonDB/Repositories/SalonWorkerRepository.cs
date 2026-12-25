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
            .Include(worker => worker.User)
            .Where(worker =>
                worker.IsActive &&
                worker.User.Role == UserRole.Worker &&
                worker.SalonId == salonId)
            .OrderBy(worker => worker.User.LastName)
            .ThenBy(worker => worker.User.FirstName)
            .ToListAsync(cancellationToken);
    }
}
