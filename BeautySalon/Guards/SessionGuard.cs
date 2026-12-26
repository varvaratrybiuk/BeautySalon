using BeautySalon.Stores;
using BeautySalonDB.Enum;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalon.Guards
{
    public sealed class SessionGuard(CurrentUserStore currentUserStore, ICustomerRepository customerRepository, ISalonWorkerRepository workerRepository) : ISessionGuard
    {
        public Task<SessionGuardResult<BeautySalonDB.Models.Customer>> EnsureCustomerAsync(
            string? unauthorizedMessage = null,
            string? missingProfileMessage = null,
            CancellationToken cancellationToken = default) =>
            EnsureRoleProfileAsync(
                UserRole.Customer,
                id => customerRepository.GetActiveByUserIdAsync(id, cancellationToken),
                unauthorizedMessage ?? "Увійдіть як клієнт, щоб виконати цю дію.",
                missingProfileMessage ?? "Для цього облікового запису не знайдено активний профіль клієнта.");

        public Task<SessionGuardResult<SalonWorker>> EnsureWorkerAsync(
            string? unauthorizedMessage = null,
            string? missingProfileMessage = null,
            CancellationToken cancellationToken = default) =>
            EnsureRoleProfileAsync(
                UserRole.Worker,
                id => workerRepository.GetActiveByUserIdAsync(id, cancellationToken),
                unauthorizedMessage ?? "Увійдіть як працівник, щоб виконати цю дію.",
                missingProfileMessage ?? "Для цього облікового запису не знайдено активний профіль працівника.");

        public SessionGuardResult<AuthenticatedUser> EnsureManager(string? unauthorizedMessage = null)
        {
            var user = currentUserStore.User;
            return user is { Role: UserRole.Manager }
                ? SessionGuardResult<AuthenticatedUser>.Success(user)
                : SessionGuardResult<AuthenticatedUser>.Fail(unauthorizedMessage ?? "Увійдіть як менеджер, щоб виконати цю дію.");
        }

        private async Task<SessionGuardResult<TProfile>> EnsureRoleProfileAsync<TProfile>(
            UserRole requiredRole,
            Func<int, Task<TProfile?>> loadProfileAsync,
            string unauthorizedMessage,
            string missingProfileMessage) where TProfile : class
        {
            var user = currentUserStore.User;
            if (user is null || user.Role != requiredRole)
                return SessionGuardResult<TProfile>.Fail(unauthorizedMessage);

            var profile = await loadProfileAsync(user.Id);
            return profile is null
                ? SessionGuardResult<TProfile>.Fail(missingProfileMessage)
                : SessionGuardResult<TProfile>.Success(profile);
        }
    }
}
