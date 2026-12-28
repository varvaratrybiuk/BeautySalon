using BeautySalon.Attributes;
using BeautySalon.Errors;
using BeautySalon.Errors.ErrorReasons;
using BeautySalon.Guards;
using BeautySalonDB.Enum;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;

namespace BeautySalon.Services;

public interface IAppointmentService
{
    Task<Result<AppointmentBookingOptions>> GetCustomerBookingOptionsAsync(CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Appointment>>> GetCustomerAppointmentsAsync(CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Appointment>>> GetWorkerAppointmentsAsync(CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Service>>> GetWorkerServicesAsync(CancellationToken cancellationToken = default);
    Task<Result> BookForCustomerAsync(int salonId, int workerId, int serviceId, DateTime startTime, CancellationToken cancellationToken = default);
    Task<Result> BookForWorkerAsync(string customerPhoneNumber, int serviceId, DateTime startTime, CancellationToken cancellationToken = default);
    Task<Result> CancelCustomerAppointmentAsync(int appointmentId, CancellationToken cancellationToken = default);
    Task<Result> CompleteWorkerAppointmentAsync(int appointmentId, CancellationToken cancellationToken = default);
}

public sealed record AppointmentBookingOptions(
    int CustomerId,
    IReadOnlyList<SalonLocation> Locations,
    IReadOnlyList<Service> Services,
    IReadOnlyList<SalonWorker> Workers);

public sealed class AppointmentService(
    IAppointmentRepository appointmentRepository,
    ISalonLocationRepository locationRepository,
    ISalonWorkerRepository workerRepository,
    IServiceRepository serviceRepository,
    IUserRepository userRepository,
    ISessionGuard sessionGuard) : IAppointmentService
{
    private const int BirthdayDiscountPercent = 5;

    public async Task<Result<AppointmentBookingOptions>> GetCustomerBookingOptionsAsync(CancellationToken cancellationToken = default)
    {
        var session = await sessionGuard.EnsureCustomerAsync(cancellationToken: cancellationToken);
        if (!session.IsSuccess)
            return Result<AppointmentBookingOptions>.Failure(AppointmentFailureReason.CustomerRequired);

        var locations = await locationRepository.GetActiveAsync(cancellationToken);
        var services = await serviceRepository.GetActiveAsync(cancellationToken);
        var workers = await workerRepository.GetActiveAsync(cancellationToken);
        return Result<AppointmentBookingOptions>.Success(new AppointmentBookingOptions(session.Profile!.Id, locations, services, workers));
    }

    public async Task<Result<IReadOnlyList<Appointment>>> GetCustomerAppointmentsAsync(CancellationToken cancellationToken = default)
    {
        var session = await sessionGuard.EnsureCustomerAsync(cancellationToken: cancellationToken);
        if (!session.IsSuccess)
            return Result<IReadOnlyList<Appointment>>.Failure(AppointmentFailureReason.CustomerRequired);

        return Result<IReadOnlyList<Appointment>>.Success(
            await appointmentRepository.GetForCustomerAsync(session.Profile!.Id, cancellationToken));
    }

    public async Task<Result<IReadOnlyList<Appointment>>> GetWorkerAppointmentsAsync(CancellationToken cancellationToken = default)
    {
        var session = await sessionGuard.EnsureWorkerAsync(cancellationToken: cancellationToken);
        if (!session.IsSuccess)
            return Result<IReadOnlyList<Appointment>>.Failure(AppointmentFailureReason.WorkerRequired);

        return Result<IReadOnlyList<Appointment>>.Success(
            await appointmentRepository.GetForWorkerAsync(session.Profile!.Id, cancellationToken));
    }

    public async Task<Result<IReadOnlyList<Service>>> GetWorkerServicesAsync(CancellationToken cancellationToken = default)
    {
        var session = await sessionGuard.EnsureWorkerAsync(cancellationToken: cancellationToken);
        if (!session.IsSuccess)
            return Result<IReadOnlyList<Service>>.Failure(AppointmentFailureReason.WorkerRequired);

        return Result<IReadOnlyList<Service>>.Success(session.Profile!.Services.OrderBy(service => service.Name).ToArray());
    }

    public async Task<Result> BookForCustomerAsync(int salonId, int workerId, int serviceId, DateTime startTime, CancellationToken cancellationToken = default)
    {
        var session = await sessionGuard.EnsureCustomerAsync(cancellationToken: cancellationToken);
        if (!session.IsSuccess)
            return Result.Failure(AppointmentFailureReason.CustomerRequired);

        if (startTime <= DateTime.Now)
            return Result.Failure(AppointmentFailureReason.InvalidTime);

        var worker = (await workerRepository.GetActiveAsync(cancellationToken)).SingleOrDefault(item => item.Id == workerId);
        var service = (await serviceRepository.GetActiveAsync(cancellationToken)).SingleOrDefault(item => item.Id == serviceId);
        if (worker is null || service is null || worker.SalonId != salonId || !worker.Services.Any(item => item.Id == serviceId))
            return Result.Failure(AppointmentFailureReason.InvalidSelection);

        var endTime = startTime.Add(service.Duration.ToTimeSpan());
        if (await appointmentRepository.IsWorkerBusyAsync(workerId, startTime, endTime, cancellationToken))
            return Result.Failure(AppointmentFailureReason.TimeUnavailable);

        var customer = session.Profile!.User;
        var discountPercent = GetBirthdayDiscountPercent(customer.BirthDate, startTime);
        appointmentRepository.Add(Appointment.CreateBooked(
            session.Profile.Id,
            startTime,
            service.Id,
            worker.Id,
            service.Price,
            discountPercent));
        await appointmentRepository.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> BookForWorkerAsync(string customerPhoneNumber, int serviceId, DateTime startTime, CancellationToken cancellationToken = default)
    {
        var session = await sessionGuard.EnsureWorkerAsync(cancellationToken: cancellationToken);
        if (!session.IsSuccess)
            return Result.Failure(AppointmentFailureReason.WorkerRequired);

        if (!ValidPhoneNumberAttribute.TryNormalizePhoneNumber(customerPhoneNumber, out var phoneNumber))
            return Result.Failure(AppointmentFailureReason.InvalidPhoneNumber);

        if (startTime <= DateTime.Now)
            return Result.Failure(AppointmentFailureReason.InvalidTime);

        var worker = session.Profile!;
        var service = worker.Services.SingleOrDefault(item => item.Id == serviceId);
        if (service is null)
            return Result.Failure(AppointmentFailureReason.WorkerServiceUnavailable);

        var user = await userRepository.GetActiveByPhoneNumberAsync(phoneNumber, cancellationToken);
        if (user?.Customer is not { IsActive: true } customer || user.Role != UserRole.Customer)
            return Result.Failure(AppointmentFailureReason.CustomerNotFound);

        var endTime = startTime.Add(service.Duration.ToTimeSpan());
        if (await appointmentRepository.IsWorkerBusyAsync(worker.Id, startTime, endTime, cancellationToken))
            return Result.Failure(AppointmentFailureReason.TimeUnavailable);

        var discountPercent = GetBirthdayDiscountPercent(user.BirthDate, startTime);
        appointmentRepository.Add(Appointment.CreateBooked(
            customer.Id,
            startTime,
            service.Id,
            worker.Id,
            service.Price,
            discountPercent));
        await appointmentRepository.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> CancelCustomerAppointmentAsync(int appointmentId, CancellationToken cancellationToken = default)
    {
        var session = await sessionGuard.EnsureCustomerAsync(cancellationToken: cancellationToken);
        if (!session.IsSuccess)
            return Result.Failure(AppointmentFailureReason.CustomerRequired);

        var cancelled = await appointmentRepository.CancelBookedForCustomerAsync(appointmentId, session.Profile!.Id, cancellationToken);
        return cancelled
            ? Result.Success()
            : Result.Failure(AppointmentFailureReason.CannotCancel);
    }

    private static int GetBirthdayDiscountPercent(DateTime? birthDate, DateTime appointmentDate)
    {
        return birthDate is { } dateOfBirth &&
               dateOfBirth.Month == appointmentDate.Month &&
               dateOfBirth.Day == appointmentDate.Day
            ? BirthdayDiscountPercent
            : 0;
    }

    public async Task<Result> CompleteWorkerAppointmentAsync(int appointmentId, CancellationToken cancellationToken = default)
    {
        var session = await sessionGuard.EnsureWorkerAsync(cancellationToken: cancellationToken);
        if (!session.IsSuccess)
            return Result.Failure(AppointmentFailureReason.WorkerRequired);

        var completed = await appointmentRepository.CompleteBookedForWorkerAsync(appointmentId, session.Profile!.Id, cancellationToken);
        return completed
            ? Result.Success()
            : Result.Failure(AppointmentFailureReason.CannotComplete);
    }
}
