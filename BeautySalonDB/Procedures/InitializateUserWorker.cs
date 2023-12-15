using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonDB.Procedures
{
    public class InitializateUserWorker
    {
        public int id_work { get; set; }
        public string wname { get; set; }
        public string wlastname { get; set; }
        public DateTime birthday { get; set; }
    }
}
