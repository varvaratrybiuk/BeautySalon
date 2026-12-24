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
        public string FirstName { get; }
        public string LastName { get; }
        public string PhoneNumber { get; }
        public DateTime BirthDate { get; }
        public string? PasswordHash { get; }
        public bool IsActive { get; }
        public IReadOnlyCollection<Appointment> Appointments => _appointments.AsReadOnly();

        private Customer() { }



    }
}
