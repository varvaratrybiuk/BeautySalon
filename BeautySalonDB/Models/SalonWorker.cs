using BeautySalonDB.Enum;
using System.ComponentModel.DataAnnotations;

namespace BeautySalonDB.Models
{

    public class SalonWorker
    {

        private List<AppointmentService> _appointmentServices = [];
        public int Id { get; }
        public string FirstName { get; }
        public string LastName { get; }
        public string PhoneNumber { get; }
        public string Position { get; }
        public DateTime Birthday { get; }
        public int SalonId { get; }
        public string? PasswordHash { get; }
        public UserRole Role { get; set; } = UserRole.Worker;
        public bool IsActive { get; }
        public SalonLocation Location { get; } 
        public IReadOnlyCollection<AppointmentService> AppointmentServices => _appointmentServices.AsReadOnly();
        private SalonWorker() { }
    }
}
