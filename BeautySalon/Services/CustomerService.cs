using BeautySalon.Attributes;
using BeautySalon.Errors;
using BeautySalon.Errors.ErrorReasons;
using BeautySalon.Guards;
using BeautySalon.Stores;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;

namespace BeautySalon.Services;

public interface ICustomerService
{
    Task<Result<User>> GetCurrentProfileAsync(CancellationToken cancellationToken = default);
    Task<Result<AuthenticatedUser>> UpdateCurrentProfileAsync(UpdateCustomerProfileRequest request, CancellationToken cancellationToken = default);
}

public sealed record UpdateCustomerProfileRequest(string FirstName, string LastName, string PhoneNumber, DateTime BirthDate);

public sealed class CustomerService(
    IUserRepository userRepository,
    ISessionGuard sessionGuard,
    CurrentUserStore currentUserStore) : ICustomerService
{
    public async Task<Result<User>> GetCurrentProfileAsync(CancellationToken cancellationToken = default)
    {
        var session = await sessionGuard.EnsureCustomerAsync(cancellationToken: cancellationToken);
        if (!session.IsSuccess)
            return Result<User>.Failure(CustomerFailureReason.SessionRequired);

        var user = await userRepository.GetActiveCustomerByUserIdAsync(session.Profile!.UserId, cancellationToken);
        return user is not null
            ? Result<User>.Success(user)
            : Result<User>.Failure(CustomerFailureReason.ProfileNotFound);
    }

    public async Task<Result<AuthenticatedUser>> UpdateCurrentProfileAsync(UpdateCustomerProfileRequest request, CancellationToken cancellationToken = default)
    {
        var session = await sessionGuard.EnsureCustomerAsync(cancellationToken: cancellationToken);
        if (!session.IsSuccess)
            return Result<AuthenticatedUser>.Failure(CustomerFailureReason.SessionRequired);

        if (!ValidPhoneNumberAttribute.TryNormalizePhoneNumber(request.PhoneNumber, out var phoneNumber))
            return Result<AuthenticatedUser>.Failure(CustomerFailureReason.InvalidPhoneNumber);

        var user = await userRepository.GetActiveCustomerByUserIdAsync(session.Profile!.UserId, cancellationToken);
        if (user is null)
            return Result<AuthenticatedUser>.Failure(CustomerFailureReason.ProfileNotFound);

        if (await userRepository.IsPhoneNumberInUseAsync(phoneNumber, user.Id, cancellationToken))
            return Result<AuthenticatedUser>.Failure(CustomerFailureReason.PhoneAlreadyExists);

        user.UpdateProfile(request.FirstName.Trim(), request.LastName.Trim(), phoneNumber, request.BirthDate);
        await userRepository.SaveChangesAsync(cancellationToken);

        var authenticatedUser = new AuthenticatedUser(user.Id, user.ToString(), user.Role);
        currentUserStore.SignIn(authenticatedUser);
        return Result<AuthenticatedUser>.Success(authenticatedUser);
    }
}
