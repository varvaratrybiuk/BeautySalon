using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonDB.Models
{
    public class Work
    {
        [Key]
        public int id_serv { get; set; }
        public int id_ord { get; set; }
        public int id_work { get; set; }
        public Order order { get; set; }
        public SalonWorker worker { get; set; }
        public Service service { get; set; }
        public Work() { }
        public Work(int id_serv, int id_ord, int id_work)
        {
            this.id_serv = id_serv;
            this.id_ord = id_ord;
            this.id_work = id_work;
        }
    }
}
