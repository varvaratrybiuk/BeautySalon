using BeautySalonDB.Models;

namespace BeautySalonDB.Repositories.Interfaces;

public interface IServiceRepository : IRepository<Service>
{
    Task<IReadOnlyList<Service>> GetActiveAsync(CancellationToken cancellationToken = default);
}
