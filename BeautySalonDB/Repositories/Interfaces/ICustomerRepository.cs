using BeautySalonDB.Models;

namespace BeautySalonDB.Repositories.Interfaces;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetActiveByUserIdAsync(int userId, CancellationToken cancellationToken = default);
}
