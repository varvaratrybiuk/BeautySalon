

namespace BeautySalon.Errors.ErrorReasons;

public static class CustomerFailureReason
{
    public static readonly Error SessionRequired = Error.Forbidden("Customer.SessionRequired", "Увійдіть як клієнт, щоб виконати цю дію.");
    public static readonly Error ProfileNotFound = Error.NotFound("Customer.ProfileNotFound", "Не вдалося знайти активний профіль клієнта.");
    public static readonly Error InvalidPhoneNumber = Error.Validation("Customer.InvalidPhoneNumber", "Введіть коректний номер телефону.");
    public static readonly Error PhoneAlreadyExists = Error.Conflict("Customer.PhoneAlreadyExists", "Обліковий запис із цим номером телефону вже існує.");
}
