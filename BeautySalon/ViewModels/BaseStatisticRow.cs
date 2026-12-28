using BeautySalonDB.Enum;

namespace BeautySalon.ViewModels;

public abstract record BaseStatisticRow(DateTime StartTime, AppointmentStatus Status)
{
    public int DiscountPercent { get; init; }

    public string StatusText => Status switch
    {
        AppointmentStatus.Booked => "Заплановано",
        AppointmentStatus.Completed => "Виконано",
        AppointmentStatus.Cancelled => "Скасовано",
        _ => Status.ToString()
    };
}

public sealed record CustomerStatisticRow(
    int AppointmentId,
    int ServiceId,
    DateTime StartTime,
    string ServiceName,
    string WorkerName,
    decimal Price,
    AppointmentStatus Status) : BaseStatisticRow(StartTime, Status);

public sealed record WorkerStatisticRow(
    int AppointmentId,
    int ServiceId,
    DateTime StartTime,
    string ServiceName,
    string CustomerName,
    decimal Price,
    AppointmentStatus Status) : BaseStatisticRow(StartTime, Status);

public sealed record ManagerCustomerStatisticsRow(
    string ServiceName,
    string WorkerName,
    DateTime StartTime,
    decimal Price,
    AppointmentStatus Status) : BaseStatisticRow(StartTime, Status);

public sealed record CustomerAppointmentRow(
    int Id,
    DateTime StartTime,
    string Services,
    string Workers,
    decimal TotalPrice,
    AppointmentStatus Status) : BaseStatisticRow(StartTime, Status);

public sealed record WorkerAppointmentRow(
    int Id,
    DateTime StartTime,
    string CustomerName,
    string ServiceName,
    decimal Price,
    AppointmentStatus Status) : BaseStatisticRow(StartTime, Status);

public sealed record ManagerWorkerRow(
    int WorkerId,
    string ServiceName,
    string WorkerName,
    decimal Price);
