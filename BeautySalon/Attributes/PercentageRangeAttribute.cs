using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalon.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class PercentageRangeAttribute(double min = -100, double max = 1000) : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not string text || string.IsNullOrWhiteSpace(text))
                return ValidationResult.Success;

            if (!decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out var percentage)
                || percentage < (decimal)min
                || percentage > (decimal)max)
            {
                return new ValidationResult(ErrorMessage ?? $"Вкажіть відсоток від {min} до {max}.");
            }

            return ValidationResult.Success;
        }
    }
}
