namespace BeautySalon.Errors.ErrorReasons;

public static class SalonFailureReason
{
    public static readonly Error ManagerRequired = Error.Forbidden("Salon.ManagerRequired", "Увійдіть як менеджер, щоб виконати цю дію.");
    public static readonly Error InvalidPercentage = Error.Validation("Salon.InvalidPercentage", "Вкажіть відсоток від -100 до 100.");
    public static readonly Error ServicesNotFound = Error.NotFound("Salon.ServicesNotFound", "Не знайдено активних послуг для оновлення.");
    public static readonly Error InvalidPrice = Error.Validation("Salon.InvalidPrice", "Результат зміни не може бути від'ємною ціною.");
}
