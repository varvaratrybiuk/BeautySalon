using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonDB.Models
{
    public class Salon_Location
    {
        [Key]
        public int id_salon { get; set; }
        public string city { get; set; }
        public string street_name { get; set; }
        public string phone_number { get; set; }
        public string email { get; set; }
        public float reiting { get; set; }
        public ICollection<SalonWorker> workers { get; set; } = new List<SalonWorker>();
        public Salon_Location() { }
        public Salon_Location( string city, string street_name, string phone_number, string email, float reiting)
        {
  
            this.city = city;
            this.street_name = street_name;
            this.phone_number = phone_number;
            this.email = email;
            this.reiting = reiting;
        }
    }
}
