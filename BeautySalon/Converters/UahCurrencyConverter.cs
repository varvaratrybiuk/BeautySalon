using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BeautySalon.Converters
{
    public sealed class UahCurrencyConverter : IValueConverter
    {
        private static readonly CultureInfo UkCulture = CultureInfo.GetCultureInfo("uk-UA");

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is null || value == DependencyProperty.UnsetValue)
                return string.Empty;

            if (!TryToDecimal(value, out var amount))
                return value.ToString() ?? string.Empty;

            var format = parameter is string customFormat && !string.IsNullOrWhiteSpace(customFormat)
                ? customFormat
                : "N2";

            var effectiveCulture = culture.Name.StartsWith("uk", StringComparison.OrdinalIgnoreCase)
                ? culture
                : UkCulture;

            return $"{amount.ToString(format, effectiveCulture)} грн";
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not string text || string.IsNullOrWhiteSpace(text))
                return DependencyProperty.UnsetValue;

            var cleaned = text
                .Replace("грн", string.Empty, StringComparison.OrdinalIgnoreCase)
                .Replace("₴", string.Empty)
                .Trim();

            var effectiveCulture = culture.Name.StartsWith("uk", StringComparison.OrdinalIgnoreCase)
                ? culture
                : UkCulture;

            if (!decimal.TryParse(cleaned, NumberStyles.Number, effectiveCulture, out var amount)
                && !decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
            {
                return DependencyProperty.UnsetValue;
            }

            if (targetType == typeof(double))
                return (double)amount;

            if (targetType == typeof(decimal?))
                return (decimal?)amount;

            return amount;
        }

        private static bool TryToDecimal(object value, out decimal amount)
        {
            switch (value)
            {
                case decimal d:
                    amount = d;
                    return true;
                case double dbl when !double.IsNaN(dbl) && !double.IsInfinity(dbl):
                    amount = (decimal)dbl;
                    return true;
                case float flt when !float.IsNaN(flt) && !float.IsInfinity(flt):
                    amount = (decimal)flt;
                    return true;
                case int i:
                    amount = i;
                    return true;
                case long l:
                    amount = l;
                    return true;
                default:
                    amount = default;
                    return false;
            }
        }
    }
}
