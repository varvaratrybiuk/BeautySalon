using BeautySalonDB.Models;

namespace BeautySalonDB.Repositories.Interfaces;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetActiveByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default);
}
