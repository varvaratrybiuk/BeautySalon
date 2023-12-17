using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonDB.Procedures
{
    public class SeeMyOrders
    {
        public int id_ord {  get; set; }
        public string? nameserv {  get; set; }
        public string? Worker { get; set; }
        public DateTime date { get; set; }
    }
}
