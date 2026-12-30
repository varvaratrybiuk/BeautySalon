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
        public int ServiceId { get; }
        public int AppointmentId { get;  }
        public int SalonWorkerId { get; }
        public decimal Price { get; }
        public Appointment Appointment { get; }
        public SalonWorker SalonWorker { get;  }
        public Service Service { get; }

        private AppointmentService() { }
    }
}
