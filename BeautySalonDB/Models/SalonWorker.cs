using BeautySalonDB.Enum;
using System.ComponentModel.DataAnnotations;

namespace BeautySalonDB.Models
{

    public class SalonWorker
    {

        private List<AppointmentService> _appointmentServices = [];
        public int Id { get; }
        public string Position { get; } = null!;
        public int SalonId { get; }
        public int UserId { get; }
        public bool IsActive { get; }
        public SalonLocation Location { get; } = null!;
        public User User { get; } = null!;
        public IReadOnlyCollection<AppointmentService> AppointmentServices => _appointmentServices.AsReadOnly();
        private SalonWorker() { }
    }
}
