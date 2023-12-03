using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonDB.Models
{
    public class Customer
    {
        [Key]
        public int id_cus { get; set; }
        public string Cname { get; set; }
        public string lastname { get; set; }
        public string phone { get; set; }
        public DateOnly birthday { get; set; } = new DateOnly();
        public ICollection<Order> orders { get; set; } = new List<Order>();

        public Customer()
        {}
        public Customer( string Cname, string lastname, string phone, DateOnly birthday)
        {
          
            this.Cname = Cname;
            this.lastname = lastname;
            this.phone = phone;
            this.birthday = birthday;
        }

    }
}
