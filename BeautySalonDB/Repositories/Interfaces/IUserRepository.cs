using BeautySalonDB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonDB.Repositories.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetActiveByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default);
        Task<User?> GetActiveCustomerByUserIdAsync(int userId, CancellationToken cancellationToken = default);
        Task<bool> IsPhoneNumberInUseAsync(string phoneNumber, int? exceptUserId = null, CancellationToken cancellationToken = default);
    }
}
