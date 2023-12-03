using System.ComponentModel.DataAnnotations;

namespace BeautySalonDB.Models
{
    public class SalonWorker
    {
        [Key]
        public int id_work { get; set; }
        public string wname { get; set; }
        public string wlastname { get; set; }
        public string position { get; set; }
        public DateOnly birthday { get; set; }
        public int id_salon { get; set; }
        public Salon_Location location { get; set; } 
        public ICollection<Work> works { get; set; } = new List<Work>();
        public SalonWorker()
        {
            birthday = new DateOnly();
        }
        public SalonWorker( string wname, string wlastname, string position, DateOnly birthday, int id_salon)
        {
            this.wname = wname;
            this.wlastname = wlastname;
            this.position = position;
            this.birthday = birthday;
            this.id_salon = id_salon;
        }
    }
}
