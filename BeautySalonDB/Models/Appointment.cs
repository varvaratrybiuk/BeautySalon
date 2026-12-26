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
        public int Id { get; private set; }
        public int CustomerId { get; private set; }
        public DateTime StartTime { get; private set; }
        public int DiscountPercent { get; private set; }
        public AppointmentStatus Status { get; private set; }
        public Customer Customer { get; private set; } = null!;
        public IReadOnlyCollection<AppointmentService> AppointmentServices => _appointmentServices.AsReadOnly();

        private Appointment() { }

        public static Appointment CreateBooked(
            int customerId,
            DateTime startTime,
            int serviceId,
            int salonWorkerId,
            decimal price)
        {
            if (customerId <= 0)
                throw new ArgumentOutOfRangeException(nameof(customerId));
            if (serviceId <= 0)
                throw new ArgumentOutOfRangeException(nameof(serviceId));
            if (salonWorkerId <= 0)
                throw new ArgumentOutOfRangeException(nameof(salonWorkerId));
            if (price < 0)
                throw new ArgumentOutOfRangeException(nameof(price));

            var appointment = new Appointment
            {
                CustomerId = customerId,
                StartTime = startTime,
                DiscountPercent = 0,
                Status = AppointmentStatus.Booked
            };
            appointment._appointmentServices.Add(AppointmentService.Create(serviceId, salonWorkerId, price));
            return appointment;
        }

        public void Cancel()
        {
            if (Status != AppointmentStatus.Booked)
                throw new InvalidOperationException("Лише запланований запис можна скасувати.");

            Status = AppointmentStatus.Cancelled;
        }

        public void Complete()
        {
            if (Status != AppointmentStatus.Booked)
                throw new InvalidOperationException("Лише запланований запис можна позначити виконаним.");

            Status = AppointmentStatus.Completed;
        }
    }
}
