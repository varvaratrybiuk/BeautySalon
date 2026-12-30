using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BeautySalonDB.Repositories;

public sealed class CustomerRepository(ApplicationConfig dbContext)
    : GenericRepository<Customer>(dbContext), ICustomerRepository
{
    public Task<Customer?> GetActiveByPhoneNumberAsync(
        string phoneNumber,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Customers
            .AsNoTracking()
            .SingleOrDefaultAsync(
                customer => customer.IsActive && customer.PhoneNumber == phoneNumber,
                cancellationToken);
    }
}
