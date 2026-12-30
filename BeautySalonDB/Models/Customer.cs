using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonDB.Models
{
    public class Customer
    {
        private readonly List<Appointment> _appointments = [];
        public int Id { get; }
        public int UserId { get; private set; }
        public bool IsActive { get; private set; } = true;
        public IReadOnlyCollection<Appointment> Appointments => _appointments.AsReadOnly();
        public User User { get; private set; } = null!;

        private Customer() { }

        internal static Customer CreateForUser(User user)
        {
            return new Customer { User = user };
        }


    }
}
