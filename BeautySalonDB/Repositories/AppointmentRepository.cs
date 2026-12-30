using BeautySalonDB.Enum;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BeautySalonDB.Repositories;

public sealed class AppointmentRepository(ApplicationConfig dbContext) : GenericRepository<Appointment>(dbContext), IAppointmentRepository
{
    public Task<Appointment?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return WithDetails(dbContext.Appointments.AsNoTracking())
            .SingleOrDefaultAsync(appointment => appointment.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Appointment>> GetForCustomerAsync(
        int customerId,
        CancellationToken cancellationToken = default)
    {
        return await WithDetails(dbContext.Appointments.AsNoTracking())
            .Where(appointment => appointment.CustomerId == customerId)
            .OrderByDescending(appointment => appointment.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Appointment>> GetForWorkerAsync(
        int workerId,
        CancellationToken cancellationToken = default)
    {
        return await WithDetails(dbContext.Appointments.AsNoTracking())
            .Where(appointment => appointment.AppointmentServices.Any(item => item.SalonWorkerId == workerId))
            .OrderByDescending(appointment => appointment.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Appointment>> GetAllForManagerAsync(CancellationToken cancellationToken = default)
    {
        return await WithDetails(dbContext.Appointments.AsNoTracking())
            .Include(appointment => appointment.AppointmentServices)
                .ThenInclude(item => item.SalonWorker)
                    .ThenInclude(worker => worker.Location)
            .OrderByDescending(appointment => appointment.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> CancelBookedForCustomerAsync(
        int appointmentId,
        int customerId,
        CancellationToken cancellationToken = default)
    {
        var appointment = await dbContext.Appointments.SingleOrDefaultAsync(
            item => item.Id == appointmentId
                && item.CustomerId == customerId
                && item.Status == AppointmentStatus.Booked
                && item.StartTime > DateTime.Now,
            cancellationToken);

        if (appointment is null)
            return false;

        appointment.Cancel();
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> CompleteBookedForWorkerAsync(
        int appointmentId,
        int workerId,
        CancellationToken cancellationToken = default)
    {
        var appointment = await dbContext.Appointments.SingleOrDefaultAsync(
            item => item.Id == appointmentId
                && item.Status == AppointmentStatus.Booked
                && item.StartTime <= DateTime.Now
                && item.AppointmentServices.Any(link => link.SalonWorkerId == workerId),
            cancellationToken);

        if (appointment is null)
            return false;

        appointment.Complete();
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<Appointment>> GetBookedForWorkerStartingBetweenAsync(
        int workerId,
        DateTime startInclusive,
        DateTime endExclusive,
        CancellationToken cancellationToken = default)
    {
        if (startInclusive >= endExclusive)
        {
            throw new ArgumentException("Кінцева дата діапазону повинна бути пізнішою за початкову.", nameof(endExclusive));
        }

        return await WithDetails(dbContext.Appointments.AsNoTracking())
            .Where(appointment =>
                appointment.StartTime >= startInclusive &&
                appointment.StartTime < endExclusive &&
                appointment.Status == AppointmentStatus.Booked &&
                appointment.AppointmentServices.Any(link => link.SalonWorkerId == workerId))
            .OrderBy(appointment => appointment.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsWorkerBusyAsync(
        int workerId,
        DateTime newStart,
        DateTime newEnd,
        CancellationToken cancellationToken = default)
    {
        if (newStart >= newEnd)
            throw new ArgumentException("Кінцевий час запису має бути пізніше за початковий.", nameof(newEnd));

        var earliestStart = newStart.Date.AddDays(-1);
        var items = await dbContext.AppointmentServices
            .Where(x => x.SalonWorkerId == workerId
                     && x.Appointment.Status == AppointmentStatus.Booked
                     && x.Appointment.StartTime >= earliestStart
                     && x.Appointment.StartTime < newEnd)
            .Select(x => new { x.AppointmentId, x.Appointment.StartTime, x.Service.Duration })
            .ToListAsync(cancellationToken);

        return items
            .GroupBy(x => new { x.AppointmentId, x.StartTime })
            .Any(g =>
            {
                var end = g.Key.StartTime.AddTicks(g.Sum(x => x.Duration.Ticks));
                return g.Key.StartTime < newEnd && newStart < end;
            });
    }

    private static IQueryable<Appointment> WithDetails(IQueryable<Appointment> query)
    {
        return query
            .Include(appointment => appointment.Customer)
                .ThenInclude(customer => customer.User)
            .Include(appointment => appointment.AppointmentServices)
                .ThenInclude(link => link.Service)
            .Include(appointment => appointment.AppointmentServices)
                .ThenInclude(link => link.SalonWorker)
                    .ThenInclude(worker => worker.User);
    }
}
