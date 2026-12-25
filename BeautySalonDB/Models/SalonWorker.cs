using BeautySalonDB.Enum;
using System.ComponentModel.DataAnnotations;

namespace BeautySalonDB.Models
{

    public class SalonWorker
    {

        private List<AppointmentService> _appointmentServices = [];
        private List<Service> _services = [];
        public int Id { get; }
        public string Position { get; } = null!;
        public int SalonId { get; }
        public int UserId { get; }
        public bool IsActive { get; }
        public SalonLocation Location { get; } = null!;
        public User User { get; } = null!;
        public IReadOnlyCollection<AppointmentService> AppointmentServices => _appointmentServices.AsReadOnly();
        public IReadOnlyCollection<Service> Services => _services.AsReadOnly();
        private SalonWorker() { }
    }
}
