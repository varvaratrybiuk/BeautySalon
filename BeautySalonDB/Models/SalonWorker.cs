using System.ComponentModel.DataAnnotations;
using WorkerDayOfWeek = BeautySalonDB.Enum.DayOfWeek;

namespace BeautySalonDB.Models
{

    public class SalonWorker
    {
        private List<AppointmentService> _appointmentServices = [];
        private List<Service> _services = [];
        private List<WorkerSchedules> _schedules = [];
        public int Id { get; }
        public string Position { get; private set; } = null!;
        public int SalonId { get; private set; }
        public int UserId { get; }
        public bool IsActive { get; private set; } = true;
        public SalonLocation Location { get; } = null!;
        public User User { get; private set; } = null!;
        public IReadOnlyCollection<AppointmentService> AppointmentServices => _appointmentServices.AsReadOnly();
        public IReadOnlyCollection<Service> Services => _services.AsReadOnly();
        public IReadOnlyCollection<WorkerSchedules> Schedules  => _schedules.AsReadOnly();
        private SalonWorker() { }

        internal static SalonWorker CreateForUser(User user, int salonId, string position, IEnumerable<Service> services)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(salonId);
            if (string.IsNullOrWhiteSpace(position))
                throw new ArgumentException("Вкажіть посаду працівника.", nameof(position));

            var worker = new SalonWorker { User = user, SalonId = salonId, Position = position.Trim() };
            worker.SetServices(services);
            return worker;
        }

        public void SetServices(IEnumerable<Service> services)
        {
            _services.Clear();
            _services.AddRange(services.DistinctBy(service => service.Id));
        }

        public void SetSchedules(IEnumerable<(WorkerDayOfWeek DayOfWeek, TimeSpan StartTime, TimeSpan EndTime)> schedules)
        {
            var scheduleEntries = schedules.ToArray();
            if (scheduleEntries.Select(schedule => schedule.DayOfWeek).Distinct().Count() != scheduleEntries.Length)
                throw new ArgumentException("Для одного дня можна вказати лише один графік.", nameof(schedules));

            _schedules.Clear();
            foreach (var schedule in scheduleEntries)
                _schedules.Add(WorkerSchedules.Create(this, schedule.DayOfWeek, schedule.StartTime, schedule.EndTime));
        }

        public void Deactivate() => IsActive = false;
    }
}
