
namespace BeautySalon.Errors.ErrorReasons
{
    public static class AuthFailureReason
    {
        public static readonly Error InvalidPhoneNumber = Error.Validation("Auth.InvalidPhoneNumber", "Введіть коректний номер телефону.");
        public static readonly Error InvalidCredentials = Error.Validation("Auth.InvalidCredentials", "Невірний номер телефону або пароль.");
        public static readonly Error PhoneAlreadyExists = Error.Validation("Auth.PhoneAlreadyExists", "Користувач з таким номером телефону вже існує.");

    }
}
