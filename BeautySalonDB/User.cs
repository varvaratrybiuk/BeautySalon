using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.IO.Packaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonDB
{
    public static class User
    {
        public static int id {  get; set; } 
        public static string Name { get; set; } = string.Empty;
        public static string Lastname { get; set; } = string.Empty;
        public static DateTime birthday { get; set; }

        public static void Initialization(string name, string lastname, int uid, DateTime birth)
        {
            User.id = uid;
            User.Name = name;
            User.Lastname = lastname;
            User.birthday = birth;
        }
        public static void UpdateName(string name, string lastname, DateTime birth)
        {
            User.Name = name;
            User.Lastname = lastname;
            User.birthday = birth;
        }
        public static string FullName
        {
            get { return User.Name + " " + User.Lastname; }
        }
    }
}
