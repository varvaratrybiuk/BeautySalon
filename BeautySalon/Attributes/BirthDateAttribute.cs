using System.ComponentModel.DataAnnotations;

namespace BeautySalon.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class BirthDateAttribute(int minAge = -1, int maxAge = 120) : ValidationAttribute
    {
        public int? MinAge { get; } = minAge >= 0 ? minAge : null;
        public int? MaxAge { get; } = maxAge >= 0 ? maxAge : null;

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null)
                return ValidationResult.Success;

            DateTime birthDate = value switch
            {
                DateTime dateTime => dateTime.Date,
                DateOnly dateOnly => dateOnly.ToDateTime(TimeOnly.MinValue).Date,
                _ => DateTime.MinValue
            };

            if (birthDate == DateTime.MinValue)
                return new ValidationResult(ErrorMessage ?? "Некоректна дата народження.");

            var today = DateTime.Today;

            if (birthDate > today)
                return new ValidationResult(ErrorMessage ?? "Дата народження не може бути в майбутньому.");

            if (MinAge is int minimumAge && birthDate > today.AddYears(-minimumAge))
                return new ValidationResult(ErrorMessage ?? $"Мінімальний вік - {minimumAge} років.");

            if (MaxAge is int maximumAge && birthDate < today.AddYears(-maximumAge))
                return new ValidationResult(ErrorMessage ?? "Некоректна дата народження.");

            return ValidationResult.Success;
        }
    }
}
