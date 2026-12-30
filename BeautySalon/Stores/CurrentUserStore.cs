using BeautySalonDB.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalon.Stores
{
    public record AuthenticatedUser(int Id, string FullName, UserRole Role);

    public class CurrentUserStore
    {
        public AuthenticatedUser? User { get; private set; }

        public bool IsAuthenticated => User != null;

        public event Action? Changed;

        public void SignIn(AuthenticatedUser user)
        {
            User = user;
            Changed?.Invoke();
        }

        public void SignOut()
        {
            User = null;
            Changed?.Invoke();
        }
    }
}
