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
        public int Id { get; }
        public string City { get; }
        public string StreetName { get; }
        public string PhoneNumber { get;  }
        public string Email { get;  }
        public decimal Rating { get; }
        public bool IsActive { get; }
        public IReadOnlyCollection<SalonWorker> Workers => _workers.AsReadOnly();
        private SalonLocation() { }
    }
}
