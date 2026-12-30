using BeautySalonDB.Models;

namespace BeautySalonDB.Repositories.Interfaces;

public interface ISalonLocationRepository : IRepository<SalonLocation>
{
    Task<IReadOnlyList<SalonLocation>> GetActiveAsync(CancellationToken cancellationToken = default);
}
