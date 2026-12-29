using BeautySalon.Attributes;
using BeautySalon.Errors;
using BeautySalon.Errors.ErrorReasons;
using BeautySalon.Guards;
using BeautySalonDB.Models;
using System;
using WorkerDayOfWeek = BeautySalonDB.Enum.DayOfWeek;
using BeautySalonDB.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using BeautySalon.Stores;

namespace BeautySalon.Services;



public interface IStaffManagementService
{
    Task<Result<IReadOnlyList<SalonWorker>>> GetWorkersAsync(CancellationToken cancellationToken = default);
    Task<Result<SalonWorker?>> GetWorkerByIdAsync(int workerId, CancellationToken cancellationToken = default);
    Task<Result<StaffCreationOptions>> GetCreationOptionsAsync(CancellationToken cancellationToken = default);
    Task<Result> AddWorkerAsync(AddWorkerRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateWorkerAsync(UpdateWorkerRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeactivateWorkerAsync(int workerId, CancellationToken cancellationToken = default);
}

public sealed record StaffCreationOptions(IReadOnlyList<SalonLocation> Locations, IReadOnlyList<Service> Services);
public sealed record WorkerScheduleInput(WorkerDayOfWeek DayOfWeek, TimeSpan StartTime, TimeSpan EndTime);
public sealed record AddWorkerRequest(
    string FirstName,
    string LastName,
    string PhoneNumber,
    string Password,
    string Position,
    DateTime BirthDate,
    int SalonId,
    IReadOnlyList<int> ServiceIds,
    IReadOnlyList<WorkerScheduleInput> Schedules);
public sealed record UpdateWorkerRequest(
    int WorkerId,
    string FirstName,
    string LastName,
    string PhoneNumber,
    DateTime BirthDate,
    IReadOnlyList<int> ServiceIds,
    IReadOnlyList<WorkerScheduleInput> Schedules);

public sealed class StaffManagementService(
    IUserRepository userRepository,
    ISalonLocationRepository locationRepository,
    IServiceRepository serviceRepository,
    ISalonWorkerRepository workerRepository,
    IPasswordHasher<User> passwordHasher,
    CurrentUserStore currentUserStore,
    ISessionGuard sessionGuard) : IStaffManagementService
{
    public async Task<Result<IReadOnlyList<SalonWorker>>> GetWorkersAsync(CancellationToken cancellationToken = default)
    {
        var manager = sessionGuard.EnsureManager();
        if (!manager.IsSuccess)
            return Result<IReadOnlyList<SalonWorker>>.Failure(SalonFailureReason.ManagerRequired);

        return Result<IReadOnlyList<SalonWorker>>.Success(await workerRepository.GetActiveForManagerAsync(cancellationToken));
    }

    public async Task<Result<SalonWorker?>> GetWorkerByIdAsync(int workerId, CancellationToken cancellationToken = default)
    {
        if(currentUserStore.User is null)
            return Result<SalonWorker?>.Failure(StaffFailureReason.Forbidden);
        if(currentUserStore.User.Id != workerId)
            return Result<SalonWorker?>.Failure(StaffFailureReason.Forbidden);
        var worker = await workerRepository.GetActiveByUserIdAsync(workerId, cancellationToken);
        if (worker is null)
            return Result<SalonWorker?>.Failure(StaffFailureReason.WorkerNotFound);
        return Result<SalonWorker?>.Success(worker);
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
        if (location is null)
            return Result.Failure(StaffFailureReason.InvalidSelection);

        if (!TryValidateServiceIds(request.ServiceIds, out var serviceIds) ||
            !TryValidateSchedules(request.Schedules))
        {
            return Result.Failure(StaffFailureReason.InvalidServicesOrSchedule);
        }

        var services = await serviceRepository.GetTrackedActiveAsync(cancellationToken);
        var selectedServices = services.Where(service => serviceIds.Contains(service.Id)).ToArray();
        if (selectedServices.Length != serviceIds.Count)
            return Result.Failure(StaffFailureReason.InvalidServicesOrSchedule);

        var user = User.CreateWorker(
            request.FirstName.Trim(),
            request.LastName.Trim(),
            phoneNumber,
            request.BirthDate,
            location.Id,
            request.Position.Trim(),
            selectedServices);
        user.SalonWorker!.SetSchedules(request.Schedules.Select(schedule =>
            (schedule.DayOfWeek, schedule.StartTime, schedule.EndTime)));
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

        var worker = await workerRepository.GetTrackedByIdAsync(request.WorkerId, cancellationToken);
        if (worker is null)
            return Result.Failure(StaffFailureReason.WorkerNotFound);

        if (await userRepository.IsPhoneNumberInUseAsync(phoneNumber, worker.UserId, cancellationToken))
            return Result.Failure(StaffFailureReason.PhoneAlreadyExists);

        if (!TryValidateServiceIds(request.ServiceIds, out var serviceIds) ||
            !TryValidateSchedules(request.Schedules))
        {
            return Result.Failure(StaffFailureReason.InvalidServicesOrSchedule);
        }

        var services = await serviceRepository.GetTrackedActiveAsync(cancellationToken);
        var selectedServices = services.Where(service => serviceIds.Contains(service.Id)).ToArray();
        if (selectedServices.Length != serviceIds.Count)
            return Result.Failure(StaffFailureReason.InvalidServicesOrSchedule);

        worker.User.UpdateProfile(request.FirstName.Trim(), request.LastName.Trim(), phoneNumber, request.BirthDate);
        worker.SetServices(selectedServices);
        worker.SetSchedules(request.Schedules.Select(schedule =>
            (schedule.DayOfWeek, schedule.StartTime, schedule.EndTime)));
        await workerRepository.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private static bool TryValidateServiceIds(IReadOnlyList<int>? requestedIds, out HashSet<int> serviceIds)
    {
        serviceIds = requestedIds?.ToHashSet() ?? [];
        return requestedIds is { Count: > 0 } &&
               serviceIds.All(id => id > 0) &&
               serviceIds.Count == requestedIds.Count;
    }

    private static bool TryValidateSchedules(IReadOnlyList<WorkerScheduleInput>? schedules)
    {
        return schedules is { Count: > 0 } &&
               schedules.All(schedule => schedule is not null) &&
               schedules.Select(schedule => schedule.DayOfWeek).Distinct().Count() == schedules.Count &&
               schedules.All(schedule =>
                   Enum.IsDefined(schedule.DayOfWeek) &&
                   schedule.StartTime >= TimeSpan.Zero &&
                   schedule.EndTime > schedule.StartTime &&
                   schedule.EndTime <= TimeSpan.FromDays(1));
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
