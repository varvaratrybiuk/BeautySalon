using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonDB.Models
{
    public class Service
    {
        private readonly List<AppointmentService> _appointmentServices = [];
        private readonly List<SalonWorker> _salonWorkers = [];
        public int Id{ get; }
        public string Name { get; } = null!;
        public decimal Price { get;  } 
        public TimeOnly Duration { get; }
        public bool IsActive { get; }
        public IReadOnlyCollection<AppointmentService> AppointmentServices => _appointmentServices.AsReadOnly();
        public IReadOnlyCollection<SalonWorker> SalonWorkers => _salonWorkers.AsReadOnly();
        private Service() { }
       
    }
}
