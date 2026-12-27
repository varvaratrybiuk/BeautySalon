using BeautySalon.Attributes;
using BeautySalon.Errors;
using BeautySalon.Errors.ErrorReasons;
using BeautySalon.Guards;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BeautySalon.Services;

public interface IStaffManagementService
{
    Task<Result<IReadOnlyList<SalonWorker>>> GetWorkersAsync(CancellationToken cancellationToken = default);
    Task<Result<StaffCreationOptions>> GetCreationOptionsAsync(CancellationToken cancellationToken = default);
    Task<Result> AddWorkerAsync(AddWorkerRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateWorkerAsync(UpdateWorkerRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeactivateWorkerAsync(int workerId, CancellationToken cancellationToken = default);
}

public sealed record StaffCreationOptions(IReadOnlyList<SalonLocation> Locations, IReadOnlyList<Service> Services);
public sealed record AddWorkerRequest(string FirstName, string LastName, string PhoneNumber, string Password, string Position, DateTime BirthDate, int SalonId, int ServiceId);
public sealed record UpdateWorkerRequest(int WorkerId, string FirstName, string LastName, string PhoneNumber, DateTime BirthDate);

public sealed class StaffManagementService(
    IUserRepository userRepository,
    ISalonLocationRepository locationRepository,
    IServiceRepository serviceRepository,
    ISalonWorkerRepository workerRepository,
    IPasswordHasher<User> passwordHasher,
    ISessionGuard sessionGuard) : IStaffManagementService
{
    public async Task<Result<IReadOnlyList<SalonWorker>>> GetWorkersAsync(CancellationToken cancellationToken = default)
    {
        var manager = sessionGuard.EnsureManager();
        if (!manager.IsSuccess)
            return Result<IReadOnlyList<SalonWorker>>.Failure(SalonFailureReason.ManagerRequired);

        return Result<IReadOnlyList<SalonWorker>>.Success(await workerRepository.GetActiveForManagerAsync(cancellationToken));
    }

    public async Task<Result<StaffCreationOptions>> GetCreationOptionsAsync(CancellationToken cancellationToken = default)
    {
        var manager = sessionGuard.EnsureManager();
        if (!manager.IsSuccess)
            return Result<StaffCreationOptions>.Failure(SalonFailureReason.ManagerRequired);

        var locations = await locationRepository.GetActiveAsync(cancellationToken);
        var services = await serviceRepository.GetActiveAsync(cancellationToken);
        return Result<StaffCreationOptions>.Success(new StaffCreationOptions(locations, services));
    }

    public async Task<Result> AddWorkerAsync(AddWorkerRequest request, CancellationToken cancellationToken = default)
    {
        var manager = sessionGuard.EnsureManager();
        if (!manager.IsSuccess)
            return Result.Failure(SalonFailureReason.ManagerRequired);

        if (!ValidPhoneNumberAttribute.TryNormalizePhoneNumber(request.PhoneNumber, out var phoneNumber))
            return Result.Failure(StaffFailureReason.InvalidPhoneNumber);

        if (await userRepository.IsPhoneNumberInUseAsync(phoneNumber, cancellationToken: cancellationToken))
            return Result.Failure(StaffFailureReason.PhoneAlreadyExists);

        var location = (await locationRepository.GetActiveAsync(cancellationToken)).SingleOrDefault(item => item.Id == request.SalonId);
        var service = (await serviceRepository.GetActiveAsync(cancellationToken)).SingleOrDefault(item => item.Id == request.ServiceId);
        if (location is null || service is null)
            return Result.Failure(StaffFailureReason.InvalidSelection);

        var user = User.CreateWorker(
            request.FirstName.Trim(),
            request.LastName.Trim(),
            phoneNumber,
            request.BirthDate,
            location.Id,
            request.Position.Trim(),
            [service]);
        user.SetPasswordHash(passwordHasher.HashPassword(user, request.Password));

        userRepository.Add(user);
        await userRepository.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> UpdateWorkerAsync(UpdateWorkerRequest request, CancellationToken cancellationToken = default)
    {
        var manager = sessionGuard.EnsureManager();
        if (!manager.IsSuccess)
            return Result.Failure(SalonFailureReason.ManagerRequired);

        if (!ValidPhoneNumberAttribute.TryNormalizePhoneNumber(request.PhoneNumber, out var phoneNumber))
            return Result.Failure(StaffFailureReason.InvalidPhoneNumber);

        if (await userRepository.IsPhoneNumberInUseAsync(phoneNumber, request.WorkerId, cancellationToken))
            return Result.Failure(StaffFailureReason.PhoneAlreadyExists);

        var worker = await workerRepository.GetTrackedByIdAsync(request.WorkerId, cancellationToken);
        if (worker is null)
            return Result.Failure(StaffFailureReason.WorkerNotFound);

        worker.User.UpdateProfile(request.FirstName.Trim(), request.LastName.Trim(), phoneNumber, request.BirthDate);
        await workerRepository.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeactivateWorkerAsync(int workerId, CancellationToken cancellationToken = default)
    {
        var manager = sessionGuard.EnsureManager();
        if (!manager.IsSuccess)
            return Result.Failure(SalonFailureReason.ManagerRequired);

        var worker = await workerRepository.GetTrackedByIdAsync(workerId, cancellationToken);
        if (worker is null)
            return Result.Failure(StaffFailureReason.WorkerNotFound);

        worker.Deactivate();
        await workerRepository.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
