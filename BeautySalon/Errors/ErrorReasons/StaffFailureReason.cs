

namespace BeautySalon.Errors.ErrorReasons;

public static class StaffFailureReason
{
    public static readonly Error InvalidPhoneNumber = Error.Validation("Staff.InvalidPhoneNumber", "Введіть коректний номер телефону.");
    public static readonly Error PhoneAlreadyExists = Error.Conflict("Staff.PhoneAlreadyExists", "Обліковий запис із цим номером телефону вже існує.");
    public static readonly Error InvalidSelection = Error.Validation("Staff.InvalidSelection", "Оберіть активну локацію.");
    public static readonly Error InvalidServicesOrSchedule = Error.Validation("Staff.InvalidServicesOrSchedule", "Оберіть принаймні одну активну послугу та задайте коректний графік хоча б на один день.");
    public static readonly Error WorkerNotFound = Error.NotFound("Staff.WorkerNotFound", "Працівника не знайдено або він уже неактивний.");
    public static readonly Error Forbidden = Error.Forbidden("Staff.Forbidden", "У вас немає прав для виконання цієї дії.");
}
