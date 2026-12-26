using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonDB.Repositories
{
    public class UserRepository(ApplicationConfig dbContext) : GenericRepository<User>(dbContext), IUserRepository
    {
        public Task<User?> GetActiveByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default)
        {
            return dbContext.Users
                .Include(user => user.SalonWorker)
                .Include(user => user.Customer)
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    user => user.PhoneNumber == phoneNumber
                        && (user.Role == BeautySalonDB.Enum.UserRole.Manager
                            || (user.SalonWorker != null && user.SalonWorker.IsActive)
                            || (user.Customer != null && user.Customer.IsActive)),
                    cancellationToken);
        }

        public Task<User?> GetActiveCustomerByUserIdAsync(int userId, CancellationToken cancellationToken = default)
        {
            return dbContext.Users
                .SingleOrDefaultAsync(
                    user => user.Id == userId
                        && user.Customer != null
                        && user.Customer.IsActive,
                    cancellationToken);
        }

        public Task<bool> IsPhoneNumberInUseAsync(
            string phoneNumber,
            int? exceptUserId = null,
            CancellationToken cancellationToken = default)
        {
            return dbContext.Users.AnyAsync(
                user => user.PhoneNumber == phoneNumber && user.Id != exceptUserId,
                cancellationToken);
        }
    }
}
