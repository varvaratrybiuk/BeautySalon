using BeautySalonDB.Enum;
using System.ComponentModel.DataAnnotations;

namespace BeautySalonDB.Models
{

    public class SalonWorker
    {

        private List<AppointmentService> _appointmentServices = [];
        private List<Service> _services = [];
        public int Id { get; }
        public string Position { get; private set; } = null!;
        public int SalonId { get; private set; }
        public int UserId { get; }
        public bool IsActive { get; private set; } = true;
        public SalonLocation Location { get; } = null!;
        public User User { get; private set; } = null!;
        public IReadOnlyCollection<AppointmentService> AppointmentServices => _appointmentServices.AsReadOnly();
        public IReadOnlyCollection<Service> Services => _services.AsReadOnly();
        private SalonWorker() { }

        internal static SalonWorker CreateForUser(User user, int salonId, string position, IEnumerable<Service> services)
        {
            if (salonId <= 0)
                throw new ArgumentOutOfRangeException(nameof(salonId));
            if (string.IsNullOrWhiteSpace(position))
                throw new ArgumentException("Вкажіть посаду працівника.", nameof(position));

            var worker = new SalonWorker { User = user, SalonId = salonId, Position = position.Trim() };
            worker._services.AddRange(services.DistinctBy(service => service.Id));
            return worker;
        }

        public void Deactivate() => IsActive = false;
    }
}
