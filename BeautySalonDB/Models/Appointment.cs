using BeautySalonDB.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonDB.Models
{
    public class Appointment
    {
        private readonly List<AppointmentService> _appointmentServices = [];
        public int Id { get; }
        public int CustomerId { get; }
        public DateTime StartTime { get; }
        public int DiscountPercent { get; }
        public AppointmentStatus Status { get; }
        public Customer Customer { get; } = null!;
        public IReadOnlyCollection<AppointmentService> AppointmentServices => _appointmentServices.AsReadOnly();

        private Appointment() { }
    }
}
