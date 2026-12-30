using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalon.Guards
{
    public sealed record SessionGuardResult<TProfile>(
    TProfile? Profile,
    string? ErrorMessage)
    {
        public bool IsSuccess => Profile is not null;

        public static SessionGuardResult<TProfile> Success(TProfile profile) =>
            new(profile, null);

        public static SessionGuardResult<TProfile> Fail(string errorMessage) =>
            new(default, errorMessage);
    }
}
