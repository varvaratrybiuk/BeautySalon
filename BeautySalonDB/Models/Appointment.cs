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
            decimal price,
            int discountPercent)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(customerId);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(serviceId);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(salonWorkerId);
            ArgumentOutOfRangeException.ThrowIfNegative(price);
            ArgumentOutOfRangeException.ThrowIfNegative(discountPercent);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(discountPercent, 100);

            var discountedPrice = decimal.Round(
                price * (100 - discountPercent) / 100m,
                2,
                MidpointRounding.AwayFromZero);

            var appointment = new Appointment
            {
                CustomerId = customerId,
                StartTime = startTime,
                DiscountPercent = discountPercent,
                Status = AppointmentStatus.Booked
            };
            appointment._appointmentServices.Add(AppointmentService.Create(serviceId, salonWorkerId, discountedPrice));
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
