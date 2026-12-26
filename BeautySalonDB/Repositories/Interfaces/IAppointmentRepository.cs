using BeautySalonDB.Models;

namespace BeautySalonDB.Repositories.Interfaces;

public interface IAppointmentRepository : IRepository<Appointment>
{
    Task<Appointment?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Appointment>> GetForCustomerAsync(int customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Appointment>> GetForWorkerAsync(int workerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Appointment>> GetAllForManagerAsync(CancellationToken cancellationToken = default);
    Task<bool> CancelBookedForCustomerAsync(int appointmentId, int customerId, CancellationToken cancellationToken = default);
    Task<bool> CompleteBookedForWorkerAsync(int appointmentId, int workerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Appointment>> GetBookedForWorkerStartingBetweenAsync(
        int workerId,
        DateTime startInclusive,
        DateTime endExclusive,
        CancellationToken cancellationToken = default);
    Task<bool> IsWorkerBusyAsync(
        int workerId,
        DateTime newStart,
        DateTime newEnd,
        CancellationToken cancellationToken = default);
}
