using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using BeautySalonDB.Models;
using BeautySalonDB.Procedures;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;


namespace BeautySalonDB
{
    public class DataAccess
    {
        public  int currentUserid { get; set; } 
        public void InsertCustomerData(string name, string lastname, string phone, DateOnly date)
        {
            using(ApplicationConfig db = new ApplicationConfig())
            {
                Customer newCustomer = new Customer(name, lastname, phone, date);
                 db.Customers.Add(newCustomer);
                 db.SaveChanges();
            }
        }
        public bool ContainsCustomersReg(string name, string lastname, string phone)
        {
            using (ApplicationConfig db = new())
            {
                var newCustomer = db.Customers.FromSql($"SELECT * FROM Customers WHERE Cname = {name} OR lastname = {lastname} OR phone = {phone}").ToList();
                
                if (newCustomer.Any())
                {
                    
                    return true;
                }
                else 
                    return false;
            }
        }
        public bool ContainsCustomersLog(string name, string lastname, string phone)
        {
            using (ApplicationConfig db = new())
            {
                var newCustomer = db.Customers.FromSql($"SELECT * FROM Customers WHERE Cname = {name} AND lastname = {lastname} AND phone = {phone}").ToList();
                if (newCustomer.Any())
                {
                    currentUserid = newCustomer.FirstOrDefault().id_cus;
                    return true;
                }
                else
                    return false;
            }
        }
        public bool ContainsWorkers(string name, string lastname, string phone){
            using (ApplicationConfig db = new())
            {
                var newWorker = db.SalonWorkers.FromSql($"SELECT * FROM SalonWorkers WHERE wname = {name} AND  wlastname = {lastname} OR  wphone = {phone}").ToList();
                if (newWorker.Any())
                {
                    currentUserid = newWorker.FirstOrDefault().id_work;
                    return true;
                }
                else
                    return false;
            }
        }
        public void InitializationUser(int id)
        {
        
            using (ApplicationConfig db = new ApplicationConfig())
            {
                if(id == 1)
                {
                    var user = db.initializateUserCutomers.FromSql($"EXEC dbo.InitializateUser {id}, {currentUserid}").ToList();
                    if (user.Any())
                      User.Initialization(user[0].Cname, user[0].lastname, user[0].id_cus);
                    
                }
                else
                {
                    var user = db.initializateUserWorkers.FromSql($"EXEC dbo.InitializateUser {id}, {currentUserid}").ToList();
                    if (user.Any())
                        User.Initialization(user[0].wname, user[0].wlastname, user[0].id_work);

                }
               
            }
        }
        public List<string> City()
        {
           
            using (ApplicationConfig db = new())
            {
                return db.Database.SqlQuery<string>($"SELECT CONCAT(city, ', ', street_name ) FROM Salon_Locations").ToList();
                
            }
            
        }
    }
}
