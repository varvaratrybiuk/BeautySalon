using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonDB.Models
{
    public class Service
    {
        [Key]
        public int id_serv { get; set; }
        public string nameserv { get; set; }
        public float price { get; set; }
        public TimeOnly duration { get; set; }
        public ICollection<Work> works { get; set; } = new List<Work>();
        public Service() { }
        public Service( string nameserv, float price, TimeOnly duration)
        {

            this.nameserv = nameserv;
            this.price = price;
            this.duration = duration;
        }
    }
}
