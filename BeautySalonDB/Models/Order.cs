using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonDB.Models
{
    public class Order
    {
        [Key]
        public int id_ord { get; set; }
        public int id_cus { get; set; }
        public DateTime date { get; set; }
        public int discount { get; set; }
        public Customer customer { get; set; }
        public ICollection<Work> works { get; set; } = new List<Work>();

        public Order() { }
        public Order(int id_cus, DateTime date, int discount)
        {
            this.id_cus = id_cus;
            this.date = date;
            this.discount = discount;
        }
    }
}
