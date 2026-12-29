using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonDB.Models
{
    public class SalonLocation
    {
        private readonly List<SalonWorker> _workers = [];
        private readonly List<SalonSchedules> _schedules = [];
        public int Id { get; }
        public string City { get; } = null!;
        public string StreetName { get; } = null!;
        public string PhoneNumber { get;  } = null!;
        public string Email { get;  } = null!;
        public decimal Rating { get; }
        public bool IsActive { get; }
        public IReadOnlyCollection<SalonWorker> Workers => _workers.AsReadOnly();
        public IReadOnlyCollection<SalonSchedules> Schedules => _schedules.AsReadOnly();
        private SalonLocation() { }
    }
}
