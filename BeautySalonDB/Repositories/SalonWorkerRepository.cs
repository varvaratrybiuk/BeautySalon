using BeautySalonDB.Enum;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BeautySalonDB.Repositories;



public sealed class SalonWorkerRepository(ApplicationConfig dbContext)
    : GenericRepository<SalonWorker>(dbContext), ISalonWorkerRepository
{
    public async Task<IReadOnlyList<SalonWorker>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.SalonWorkers
            .AsNoTracking()
            .Include(worker => worker.User)
            .Include(worker => worker.Services)
            .Include(worker => worker.Schedules)
            .Where(worker => worker.IsActive && worker.User.Role == UserRole.Worker)
            .OrderBy(worker => worker.User.LastName)
            .ThenBy(worker => worker.User.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task<SalonWorker?> GetActiveByUserIdAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.SalonWorkers
            .AsNoTracking()
            .Include(worker => worker.User)
            .Include(worker => worker.Services)
            .Include(worker => worker.Schedules)
            .Include(worker => worker.Location)
                .ThenInclude(location => location.Schedules)
            .Where(worker =>
                worker.IsActive &&
                worker.User.Role == UserRole.Worker &&
                worker.UserId == userId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SalonWorker>> GetActiveForManagerAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.SalonWorkers
            .AsNoTracking()
            .Include(worker => worker.User)
            .Include(worker => worker.Services)
            .Include(worker => worker.Schedules)
            .Include(worker => worker.Location)
            .Where(worker => worker.IsActive && worker.User.Role == UserRole.Worker)
            .OrderBy(worker => worker.User.LastName)
            .ThenBy(worker => worker.User.FirstName)
            .ToListAsync(cancellationToken);
    }

    public Task<SalonWorker?> GetTrackedByIdAsync(int workerId, CancellationToken cancellationToken = default)
    {
        return dbContext.SalonWorkers
            .Include(worker => worker.User)
            .Include(worker => worker.Services)
            .Include(worker => worker.Schedules)
            .SingleOrDefaultAsync(
                worker => worker.Id == workerId && worker.IsActive && worker.User.Role == UserRole.Worker,
                cancellationToken);
    }

    public async Task<IReadOnlyList<SalonWorker>> GetActiveBySalonAsync(
        int salonId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.SalonWorkers
            .AsNoTracking()
            .Include(worker => worker.User)
            .Include(worker => worker.Services)
            .Where(worker =>
                worker.IsActive &&
                worker.User.Role == UserRole.Worker &&
                worker.SalonId == salonId)
            .OrderBy(worker => worker.User.LastName)
            .ThenBy(worker => worker.User.FirstName)
            .ToListAsync(cancellationToken);
    }
}
