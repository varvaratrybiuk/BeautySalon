using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BeautySalon.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public partial class ValidPhoneNumberAttribute : ValidationAttribute
    {
        [GeneratedRegex(@"^(?:\+?380\d{9}|0\d{9})$", RegexOptions.CultureInvariant)]
        private static partial Regex UkrainianPhoneNumber();

        [GeneratedRegex(@"[\s().-]", RegexOptions.CultureInvariant)]
        private static partial Regex FormattingCharacters();

        public ValidPhoneNumberAttribute()
        {
            ErrorMessage = "Введіть коректний номер телефону, наприклад +380991234567.";
        }

        public static bool TryNormalizePhoneNumber(string? value, out string normalizedPhoneNumber)
        {
            normalizedPhoneNumber = string.Empty;
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            var unformattedPhoneNumber = FormattingCharacters().Replace(value, string.Empty);
            if (!UkrainianPhoneNumber().IsMatch(unformattedPhoneNumber))
            {
                return false;
            }

            var plainPhoneNumber = unformattedPhoneNumber.StartsWith('+')
                 ? "0" + unformattedPhoneNumber[4..]
                 : unformattedPhoneNumber.StartsWith("380", StringComparison.Ordinal)
                     ? "0" + unformattedPhoneNumber[3..]
                     : unformattedPhoneNumber;

            normalizedPhoneNumber = $"({plainPhoneNumber[..3]})-{plainPhoneNumber[3..6]}-{plainPhoneNumber[6..8]}-{plainPhoneNumber[8..10]}";
            return true;
        }

        public override bool IsValid(object? value)
        {
            return value is null || value is string { Length: 0 } ||
                   value is string phoneNumber && TryNormalizePhoneNumber(phoneNumber, out _);
        }
    }
}
