using BeautySalonDB.Models;

namespace BeautySalonDB.Repositories.Interfaces;

public interface ISalonWorkerRepository : IRepository<SalonWorker>
{
    Task<IReadOnlyList<SalonWorker>> GetActiveAsync(CancellationToken cancellationToken = default);
    Task<SalonWorker?> GetActiveByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SalonWorker>> GetActiveForManagerAsync(CancellationToken cancellationToken = default);
    Task<SalonWorker?> GetTrackedByIdAsync(int workerId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SalonWorker>> GetActiveBySalonAsync(
        int salonId,
        CancellationToken cancellationToken = default);
}
