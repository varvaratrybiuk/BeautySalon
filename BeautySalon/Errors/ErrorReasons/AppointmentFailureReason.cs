using BeautySalon.Errors;

namespace BeautySalon.Errors.ErrorReasons;

public static class AppointmentFailureReason
{
    public static readonly Error CustomerRequired = Error.Forbidden("Appointment.CustomerRequired", "Увійдіть як клієнт, щоб виконати цю дію.");
    public static readonly Error WorkerRequired = Error.Forbidden("Appointment.WorkerRequired", "Увійдіть як працівник, щоб виконати цю дію.");
    public static readonly Error InvalidTime = Error.Validation("Appointment.InvalidTime", "Оберіть час у майбутньому.");
    public static readonly Error SalonUnavailable = Error.Validation("Appointment.SalonUnavailable", "Салон зачинений у вибраний час.");
    public static readonly Error WorkerUnavailable = Error.Validation("Appointment.WorkerUnavailable", "Працівник не працює у вибраний час.");
    public static readonly Error InvalidSelection = Error.Validation("Appointment.InvalidSelection", "Обраний майстер не працює з вибраною послугою.");
    public static readonly Error WorkerServiceUnavailable = Error.Validation("Appointment.WorkerServiceUnavailable", "Обрана послуга більше не надається цим працівником. Оновіть список послуг.");
    public static readonly Error InvalidPhoneNumber = Error.Validation("Appointment.InvalidPhoneNumber", "Введіть коректний номер телефону клієнта.");
    public static readonly Error CustomerNotFound = Error.NotFound("Appointment.CustomerNotFound", "Активного клієнта з таким номером телефону не знайдено.");
    public static readonly Error TimeUnavailable = Error.Conflict("Appointment.TimeUnavailable", "Цей час зайнятий. Оберіть інший час.");
    public static readonly Error CannotCancel = Error.Conflict("Appointment.CannotCancel", "Запис не можна скасувати. Оновіть список і спробуйте ще раз.");
    public static readonly Error CannotComplete = Error.Conflict("Appointment.CannotComplete", "Цей запис не можна позначити виконаним. Оновіть список і спробуйте ще раз.");
}
