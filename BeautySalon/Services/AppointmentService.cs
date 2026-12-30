using BeautySalon.Attributes;
using BeautySalon.Errors;
using BeautySalon.Errors.ErrorReasons;
using BeautySalon.Guards;
using System.Globalization;
using BeautySalonDB.Enum;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;

namespace BeautySalon.Services;

public interface IAppointmentService
{
    Task<Result<AppointmentBookingOptions>> GetCustomerBookingOptionsAsync(CancellationToken cancellationToken = default);
    Task<Result<CustomerBookingAvailability>> GetCustomerBookingAvailabilityAsync(
        int salonId,
        int workerId,
        int serviceId,
        DateTime appointmentDate,
        CancellationToken cancellationToken = default);
    Task<Result<CustomerBookingAvailability>> GetWorkerBookingAvailabilityAsync(
        int serviceId,
        DateTime appointmentDate,
        CancellationToken cancellationToken = default);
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

public sealed record CustomerBookingAvailability(
    string WorkerWorkingHours,
    string SalonWorkingHours,
    IReadOnlyList<string> AvailableStartTimes);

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

    public async Task<Result<CustomerBookingAvailability>> GetCustomerBookingAvailabilityAsync(
        int salonId,
        int workerId,
        int serviceId,
        DateTime appointmentDate,
        CancellationToken cancellationToken = default)
    {
        var session = await sessionGuard.EnsureCustomerAsync(cancellationToken: cancellationToken);
        if (!session.IsSuccess)
            return Result<CustomerBookingAvailability>.Failure(AppointmentFailureReason.CustomerRequired);

        var date = appointmentDate.Date;
        if (date < DateTime.Today)
            return Result<CustomerBookingAvailability>.Failure(AppointmentFailureReason.InvalidTime);

        var worker = (await workerRepository.GetActiveAsync(cancellationToken)).SingleOrDefault(item => item.Id == workerId);
        var location = (await locationRepository.GetActiveAsync(cancellationToken)).SingleOrDefault(item => item.Id == salonId);
        var service = (await serviceRepository.GetActiveAsync(cancellationToken)).SingleOrDefault(item => item.Id == serviceId);
        if (worker is null || location is null || service is null || worker.SalonId != salonId || !worker.Services.Any(item => item.Id == serviceId))
            return Result<CustomerBookingAvailability>.Failure(AppointmentFailureReason.InvalidSelection);

        var availability = await CalculateBookingAvailabilityAsync(worker, location, service, date, cancellationToken);
        return Result<CustomerBookingAvailability>.Success(availability);
    }

    public async Task<Result<CustomerBookingAvailability>> GetWorkerBookingAvailabilityAsync(
        int serviceId,
        DateTime appointmentDate,
        CancellationToken cancellationToken = default)
    {
        var session = await sessionGuard.EnsureWorkerAsync(cancellationToken: cancellationToken);
        if (!session.IsSuccess)
            return Result<CustomerBookingAvailability>.Failure(AppointmentFailureReason.WorkerRequired);

        var date = appointmentDate.Date;
        if (date < DateTime.Today)
            return Result<CustomerBookingAvailability>.Failure(AppointmentFailureReason.InvalidTime);

        var worker = session.Profile!;
        var service = worker.Services.SingleOrDefault(item => item.Id == serviceId);
        if (service is null)
            return Result<CustomerBookingAvailability>.Failure(AppointmentFailureReason.WorkerServiceUnavailable);

        var availability = await CalculateBookingAvailabilityAsync(worker, worker.Location, service, date, cancellationToken);
        return Result<CustomerBookingAvailability>.Success(availability);
    }

    private async Task<CustomerBookingAvailability> CalculateBookingAvailabilityAsync(
        SalonWorker worker,
        SalonLocation location,
        Service service,
        DateTime date,
        CancellationToken cancellationToken)
    {
        var dayOfWeek = (BeautySalonDB.Enum.DayOfWeek)date.DayOfWeek;
        var workerSchedule = worker.Schedules.SingleOrDefault(schedule => schedule.DayOfWeek == dayOfWeek);
        var salonSchedule = location.Schedules.SingleOrDefault(schedule => schedule.DayOfWeek == dayOfWeek);
        var workingHours = FormatWorkingHours(workerSchedule?.StartTime, workerSchedule?.EndTime);
        var salonHours = FormatWorkingHours(salonSchedule?.StartTime, salonSchedule?.EndTime);
        if (workerSchedule is null || salonSchedule is null)
            return new CustomerBookingAvailability(workingHours, salonHours, []);

        var openingTime = workerSchedule.StartTime > salonSchedule.StartTime
            ? workerSchedule.StartTime
            : salonSchedule.StartTime;
        var closingTime = workerSchedule.EndTime < salonSchedule.EndTime
            ? workerSchedule.EndTime
            : salonSchedule.EndTime;
        var duration = service.Duration.ToTimeSpan();
        if (openingTime >= closingTime || duration <= TimeSpan.Zero)
            return new CustomerBookingAvailability(workingHours, salonHours, []);

        var bookedAppointments = await appointmentRepository.GetBookedForWorkerStartingBetweenAsync(
            worker.Id,
            date.AddDays(-1),
            date.AddDays(1),
            cancellationToken);
        var occupiedIntervals = bookedAppointments
            .Select(appointment => (
                Start: appointment.StartTime,
                End: appointment.StartTime.AddTicks(appointment.AppointmentServices.Sum(item => item.Service.Duration.Ticks))))
            .ToArray();

        var availableStartTimes = new List<string>();
        for (var start = openingTime; start + duration <= closingTime; start = start.Add(TimeSpan.FromMinutes(30)))
        {
            var startDateTime = date.Add(start);
            var endDateTime = startDateTime.Add(duration);
            if (startDateTime <= DateTime.Now ||
                occupiedIntervals.Any(interval => interval.Start < endDateTime && startDateTime < interval.End))
            {
                continue;
            }

            availableStartTimes.Add(start.ToString(@"hh\:mm", CultureInfo.InvariantCulture));
        }

        return new CustomerBookingAvailability(workingHours, salonHours, availableStartTimes);
    }

    private static string FormatWorkingHours(TimeSpan? startTime, TimeSpan? endTime) =>
        startTime is { } start && endTime is { } end
            ? $"{start.ToString(@"hh\:mm", CultureInfo.InvariantCulture)} - {end.ToString(@"hh\:mm", CultureInfo.InvariantCulture)}"
            : "Вихідний";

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
        var location = (await locationRepository.GetActiveAsync(cancellationToken)).SingleOrDefault(item => item.Id == salonId);
        var service = (await serviceRepository.GetActiveAsync(cancellationToken)).SingleOrDefault(item => item.Id == serviceId);
        if (worker is null || location is null || service is null || worker.SalonId != salonId || !worker.Services.Any(item => item.Id == serviceId))
            return Result.Failure(AppointmentFailureReason.InvalidSelection);

        var endTime = startTime.Add(service.Duration.ToTimeSpan());
        if (!IsWithinSchedule(location.Schedules, startTime, endTime, schedule => schedule.DayOfWeek, schedule => schedule.StartTime, schedule => schedule.EndTime))
            return Result.Failure(AppointmentFailureReason.SalonUnavailable);

        if (!IsWithinSchedule(worker.Schedules, startTime, endTime, schedule => schedule.DayOfWeek, schedule => schedule.StartTime, schedule => schedule.EndTime))
            return Result.Failure(AppointmentFailureReason.WorkerUnavailable);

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
        if (!IsWithinSchedule(worker.Location.Schedules, startTime, endTime, schedule => schedule.DayOfWeek, schedule => schedule.StartTime, schedule => schedule.EndTime))
            return Result.Failure(AppointmentFailureReason.SalonUnavailable);

        if (!IsWithinSchedule(worker.Schedules, startTime, endTime, schedule => schedule.DayOfWeek, schedule => schedule.StartTime, schedule => schedule.EndTime))
            return Result.Failure(AppointmentFailureReason.WorkerUnavailable);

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

    private static bool IsWithinSchedule<TSchedule>(
        IEnumerable<TSchedule> schedules,
        DateTime startTime,
        DateTime endTime,
        Func<TSchedule, BeautySalonDB.Enum.DayOfWeek> getDayOfWeek,
        Func<TSchedule, TimeSpan> getOpeningTime,
        Func<TSchedule, TimeSpan> getClosingTime)
    {
        if (startTime.Date != endTime.Date)
            return false;

        var dayOfWeek = (BeautySalonDB.Enum.DayOfWeek)startTime.DayOfWeek;
        var start = startTime.TimeOfDay;
        var end = endTime.TimeOfDay;
        return schedules.Any(schedule =>
            getDayOfWeek(schedule) == dayOfWeek &&
            getOpeningTime(schedule) <= start &&
            getClosingTime(schedule) >= end);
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
