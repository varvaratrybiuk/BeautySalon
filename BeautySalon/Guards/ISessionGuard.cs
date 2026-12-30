using BeautySalonDB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BeautySalon.Guards
{
    public interface ISessionGuard
    {
        Task<SessionGuardResult<BeautySalonDB.Models.Customer>> EnsureCustomerAsync(
            string? unauthorizedMessage = null,
            string? missingProfileMessage = null,
            CancellationToken cancellationToken = default);

        Task<SessionGuardResult<SalonWorker>> EnsureWorkerAsync(
            string? unauthorizedMessage = null,
            string? missingProfileMessage = null,
            CancellationToken cancellationToken = default);

        SessionGuardResult<BeautySalon.Stores.AuthenticatedUser> EnsureManager(
            string? unauthorizedMessage = null);
    }
}
