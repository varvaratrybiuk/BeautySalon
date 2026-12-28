using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BeautySalonDB.Repositories;

public sealed class CustomerRepository(ApplicationConfig dbContext)
    : GenericRepository<Customer>(dbContext), ICustomerRepository
{
    public Task<Customer?> GetActiveByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return dbContext.Customers
            .AsNoTracking()
            .Include(customer => customer.User)
            .SingleOrDefaultAsync(
                customer => customer.IsActive && customer.UserId == userId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Customer>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Customers
            .AsNoTracking()
            .Include(customer => customer.User)
            .Where(customer => customer.IsActive)
            .OrderBy(customer => customer.User.LastName)
            .ThenBy(customer => customer.User.FirstName)
            .ToListAsync(cancellationToken);
    }
}
