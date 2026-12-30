using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BeautySalon.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public partial class StrongPasswordAttribute : ValidationAttribute
    {
        public StrongPasswordAttribute()
        {
            ErrorMessage = "Пароль повинен містити від 8 символів без пробілів та містити великі й малі літери, цифри та спецсимволи.";
        }

        public override bool IsValid(object? value)
        {
            if (value is not string password || password.Length == 0)
                return true;

            return PasswordRegex().IsMatch(password);
        }

        [GeneratedRegex(@"^(?=.*\p{Ll})(?=.*\p{Lu})(?=.*\d)(?=.*[^\p{L}\d\s])\S{8,64}$", RegexOptions.Compiled)]
        private static partial Regex PasswordRegex();
    }
}
