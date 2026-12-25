using BeautySalonDB.Models;

namespace BeautySalonDB.Repositories.Interfaces;

public interface ISalonWorkerRepository : IRepository<SalonWorker>
{


    Task<IReadOnlyList<SalonWorker>> GetActiveBySalonAsync(
        int salonId,
        CancellationToken cancellationToken = default);
}
