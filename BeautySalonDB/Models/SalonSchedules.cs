using ScheduleDayOfWeek = BeautySalonDB.Enum.DayOfWeek;

namespace BeautySalonDB.Models
{
    public class SalonSchedules
    {
        public int SalonId { get; }
        public ScheduleDayOfWeek DayOfWeek { get; }
        public TimeSpan StartTime { get; }
        public TimeSpan EndTime { get; }

        public SalonLocation Salon { get; } = null!;
        private SalonSchedules() { }
    }
}
