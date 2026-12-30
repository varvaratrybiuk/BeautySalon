using System.Globalization;
using System.Windows;
using System.Windows.Data;
using BeautySalon.Attributes;

namespace BeautySalon.Converters
{
    public sealed class UkrainianPhoneNumberConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is null || value == DependencyProperty.UnsetValue)
                return string.Empty;

            if (value is not string phoneNumber ||
                !ValidPhoneNumberAttribute.TryNormalizePhoneNumber(phoneNumber, out var normalizedPhoneNumber))
            {
                return value.ToString() ?? string.Empty;
            }

            var digits = string.Concat(normalizedPhoneNumber.Where(char.IsDigit));
            return $"+380 {digits[1..3]}-{digits[3..6]}-{digits[6..8]}-{digits[8..10]}";
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is null || value == DependencyProperty.UnsetValue)
                return string.Empty;

            var phoneNumber = value.ToString() ?? string.Empty;
            return ValidPhoneNumberAttribute.TryNormalizePhoneNumber(phoneNumber, out var normalizedPhoneNumber)
                ? normalizedPhoneNumber
                : phoneNumber;
        }
    }
}
