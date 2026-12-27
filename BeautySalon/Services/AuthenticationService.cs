using BeautySalon.Attributes;
using BeautySalon.Errors;
using BeautySalon.Errors.ErrorReasons;
using BeautySalon.Stores;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon.Services
{
    public interface IAuthenticationService
    {
        Task<Result<AuthenticatedUser>> LoginAsync(
            string phoneNumber,
            string password,
            CancellationToken cancellationToken = default);
        Task<Result> RegisterCustomerAsync(
            RegisterCustomerRequest request,
            CancellationToken cancellationToken = default);
        void Logout();
    }
    public sealed record RegisterCustomerRequest(string FirstName, string LastName, string PhoneNumber, DateTime BirthDate, string Password);
    public sealed class AuthenticationService(IUserRepository userRepository,  
        IPasswordHasher<User> userPasswordHasher,
        CurrentUserStore store) : IAuthenticationService
    {
        public async Task<Result<AuthenticatedUser>> LoginAsync(
            string phoneNumber,
            string password,
            CancellationToken cancellationToken = default)
        {
            if (!ValidPhoneNumberAttribute.TryNormalizePhoneNumber(phoneNumber, out var normalizedPhone))
                return Result<AuthenticatedUser>.Failure(AuthFailureReason.InvalidPhoneNumber);

            var user = await userRepository.GetActiveByPhoneNumberAsync(normalizedPhone, cancellationToken);
            if (user is null
                || user.PasswordHash is null
                || userPasswordHasher.VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Failed)
            {
                return Result<AuthenticatedUser>.Failure(AuthFailureReason.InvalidCredentials);
            }

            var authenticatedUser = new AuthenticatedUser(user.Id, user.ToString(), user.Role);
            store.SignIn(authenticatedUser);
            return Result<AuthenticatedUser>.Success(authenticatedUser);
        }

        public async Task<Result> RegisterCustomerAsync(
            RegisterCustomerRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!ValidPhoneNumberAttribute.TryNormalizePhoneNumber(request.PhoneNumber, out var normalizedPhone))
                return Result.Failure(AuthFailureReason.InvalidPhoneNumber);

            var existingUser = await userRepository.GetActiveByPhoneNumberAsync(normalizedPhone, cancellationToken);
            if (existingUser is not null)
                return Result.Failure(AuthFailureReason.PhoneAlreadyExists);

            var user = User.CreateCustomer(
                request.FirstName.Trim(),
                request.LastName.Trim(),
                normalizedPhone,
                request.BirthDate);

            user.SetPasswordHash(userPasswordHasher.HashPassword(user, request.Password));
            userRepository.Add(user);
            await userRepository.SaveChangesAsync(cancellationToken);
            return Result.Success();
    
        }

        public void Logout() => store.SignOut();
    }
}
