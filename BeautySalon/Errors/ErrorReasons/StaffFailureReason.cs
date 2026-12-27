

namespace BeautySalon.Errors.ErrorReasons;

public static class StaffFailureReason
{
    public static readonly Error InvalidPhoneNumber = Error.Validation("Staff.InvalidPhoneNumber", "Введіть коректний номер телефону.");
    public static readonly Error PhoneAlreadyExists = Error.Conflict("Staff.PhoneAlreadyExists", "Обліковий запис із цим номером телефону вже існує.");
    public static readonly Error InvalidSelection = Error.Validation("Staff.InvalidSelection", "Оберіть активну локацію та послугу.");
    public static readonly Error WorkerNotFound = Error.NotFound("Staff.WorkerNotFound", "Працівника не знайдено або він уже неактивний.");
}
