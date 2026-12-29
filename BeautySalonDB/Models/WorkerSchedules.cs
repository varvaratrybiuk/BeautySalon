using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ScheduleDayOfWeek = BeautySalonDB.Enum.DayOfWeek;

namespace BeautySalonDB.Models
{
    public class WorkerSchedules
    {
        public int SalonWorkerId { get; private set; }
        public ScheduleDayOfWeek DayOfWeek { get; private set; }
        public TimeSpan StartTime { get; private set; }
        public TimeSpan EndTime { get; private set; }

        public SalonWorker Worker { get; private set; } = null!;
        private WorkerSchedules() { }

        internal static WorkerSchedules Create(
            SalonWorker worker,
            ScheduleDayOfWeek dayOfWeek,
            TimeSpan startTime,
            TimeSpan endTime)
        {
            if (startTime < TimeSpan.Zero || endTime <= startTime || endTime > TimeSpan.FromDays(1))
                throw new ArgumentOutOfRangeException(nameof(endTime), "Робочий графік має містити коректний проміжок часу.");

            return new WorkerSchedules
            {
                Worker = worker,
                DayOfWeek = dayOfWeek,
                StartTime = startTime,
                EndTime = endTime
            };
        }
    }
}
