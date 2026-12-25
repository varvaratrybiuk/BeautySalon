using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonDB.Models
{
    public class AppointmentService
    {
        public int ServiceId { get; private set; }
        public int AppointmentId { get; private set; }
        public int SalonWorkerId { get; private set; }
        public decimal Price { get; private set; }
        public Appointment Appointment { get; private set; } = null!;
        public SalonWorker SalonWorker { get; private set; } = null!;
        public Service Service { get; private set; } = null!;

        private AppointmentService() { }

        internal static AppointmentService Create(int serviceId, int salonWorkerId, decimal price)
        {
            return new AppointmentService
            {
                ServiceId = serviceId,
                SalonWorkerId = salonWorkerId,
                Price = price
            };
        }
    }
}
