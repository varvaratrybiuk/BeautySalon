using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using BeautySalonDB.Models;
using BeautySalonDB.Select;
using BeautySalonDB.Procedures;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System.Text.RegularExpressions;



namespace BeautySalonDB
{
    public class DataAccess
    {
        public int currentUserid { get; set; }
        public bool InsertCustomerData(string name, string lastname, string phone, DateTime date)
        {

            if (CheckNumber(phone))
            {
                using (ApplicationConfig db = new ApplicationConfig())
                {
                    Customer newCustomer = new Customer(name, lastname, phone, date);
                    db.Customers.Add(newCustomer);
                    db.SaveChanges();
                    return true;
                }
            }
            else
                return false;
        }
        public bool InsertWorkerData(string name, string lastname, string phone, DateTime date, string position, int id_salon)
        {

            if (CheckNumber(phone))
            {
                using (ApplicationConfig db = new ApplicationConfig())
                {
                    SalonWorker salonWorker = new SalonWorker(name, lastname, phone, position, date, id_salon);
                    db.SalonWorkers.Add(salonWorker);
                    db.SaveChanges();
                    return true;
                }
            }
            else
                return false;
        }
        private bool CheckNumber(string phone)
        {
            Regex regex = new Regex(@"\(0[0-9][0-9]\)-[0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]");
            Match match = regex.Match(phone);
            if (match.Success)
            {
                return true;
            }
            return false;
        }
        public bool ContainsCustomersReg(string name, string lastname, string phone)
        {
            if (CheckNumber(phone))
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
            else { return false; }
        }

        public bool ContainsCustomersLog(string name, string lastname, string phone)
        {
            if (CheckNumber(phone))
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
            else { return false; }
        }
        public bool ContainsWorkersLog(string name, string lastname, string phone)
        {
            if (CheckNumber(phone))
            {
                using (ApplicationConfig db = new())
                {
                    var newWorker = db.SalonWorkers.FromSql($"SELECT * FROM SalonWorkers WHERE wname = {name} AND wlastname = {lastname} AND  wphone = {phone}").ToList();
                    if (newWorker.Any())
                    {
                        currentUserid = newWorker.FirstOrDefault().id_work;
                        return true;
                    }
                    else
                        return false;
                }
            }
            else { return false; }
        }
        public bool IsItManager(string name, string lastname, string phone)
        {
            if (CheckNumber(phone))
            {
                using (ApplicationConfig db = new())
                {
                    var newWorker = db.SalonWorkers.FromSql($"SELECT * FROM SalonWorkers WHERE wname = {name} AND wlastname = {lastname} AND  wphone = {phone} AND position LIKE 'Директор'").ToList();
                    if (newWorker.Any())
                    {
                        currentUserid = newWorker.FirstOrDefault().id_work;
                        return true;
                    }
                    else
                        return false;
                }
            }
            else { return false; }
        }
        public bool ContainsWorkersReg(string name, string lastname, string phone)
        {
            if (CheckNumber(phone))
            {
                using (ApplicationConfig db = new())
                {
                    var newWorker = db.SalonWorkers.FromSql($"SELECT * FROM SalonWorkers WHERE wname = {name} OR  wlastname = {lastname} OR  wphone = {phone}").ToList();
                    if (newWorker.Any())
                    {
                        currentUserid = newWorker.FirstOrDefault().id_work;
                        return true;
                    }
                    else
                        return false;
                }
            }
            else { return false; }
        }
        public void InitializationUser(int id)
        {

            using (ApplicationConfig db = new ApplicationConfig())
            {
                if (id == 1)
                {
                    var user = db.initializateUserCutomers.FromSql($"EXEC dbo.InitializateUser {id}, {currentUserid}").ToList();
                    if (user.Any())
                        User.Initialization(user[0].Cname, user[0].lastname, user[0].id_cus, user[0].birthday);

                }
                else
                {
                    var user = db.initializateUserWorkers.FromSql($"EXEC dbo.InitializateUser {id}, {currentUserid}").ToList();
                    if (user.Any())
                        User.Initialization(user[0].wname, user[0].wlastname, user[0].id_work, user[0].birthday);

                }

            }
        }
        public List<SelectLocation> City()
        {

            using (ApplicationConfig db = new())
            {
                var location = db.selectLocations.FromSql($"SELECT id_salon, CONCAT(city, ', ', street_name ) as Salonstreet FROM Salon_Locations").ToList();
                return location;
            }

        }
        public List<SalonWorkSelect> SalonWorkers(int id_salon)
        {
            using (ApplicationConfig db = new())
            {
                var Work = db.salonWorkSelects.FromSql($"SELECT CONCAT(wname, ' ', wlastname, ', ', position) AS FullName, id_work FROM SalonWorkers WHERE id_salon = {id_salon}").ToList();
                return Work;
            }
        }
        public List<SelectService> SelectServ()
        {
            using (ApplicationConfig db = new())
            {
                var serv =  db.selectServices.FromSql($"SELECT id_serv, price, nameserv FROM Services").ToList();
                return serv;
            }
        }
        public string MakeanOrder(int id_cus, DateTime date, int discount, int id_service, int id_worker)
        {
            var message = new SqlParameter
            {
                ParameterName = "message",
                SqlDbType = SqlDbType.NVarChar,
                Size = 150,
                Direction = ParameterDirection.Output,
            };
            var SQLdate = new SqlParameter
            {
                ParameterName = "date",
                SqlDbType = SqlDbType.DateTime,
                Value = date,
            };
            using (ApplicationConfig db = new())
            {
                db.Database.ExecuteSqlRaw($"EXEC dbo.MakeanOrder {id_cus}, @date , {discount}, {id_service}, {id_worker}, @message OUTPUT", SQLdate, message);
            }
            return message.Value.ToString();
        }
        public List<SeeMyOrders> SeemyOrders(int id_cus, DateTime date)
        {
            using (ApplicationConfig db = new())
            {
                var orders = db.seeMyOrders.FromSql($"EXEC SeeMyOrders {id_cus}, {date}").ToList();
                return orders;
            }

        }
        public List<SeeMyOrders> SeeMyAllOrders(int id_cus)
        {
            using (ApplicationConfig db = new())
            {
                var orders = db.seeMyOrders.FromSql($"EXEC SeeMyAllOrders {id_cus}").ToList();
                return orders;
            }
        }
        public bool UpdateCustomerData(string name, string lastname, string phone, DateTime birthday, int id_cus)
        {
            if (CheckNumber(phone))
            {
                using (ApplicationConfig db = new())
                {
                    db.Database.ExecuteSql($"UPDATE Customers SET Cname = {name}, lastname = {lastname}, phone = {phone}, birthday = {birthday} WHERE id_cus = {id_cus}");
                }
                return true;
            }
            return false;
        }
        public List<Customer> SelectCustomer(int index)
        {
            using (ApplicationConfig db = new())
            {
                var customer = db.Customers.FromSql($"SELECT * FROM Customers WHERE id_cus = {index}").ToList();
                return customer;
            }

        }
        public List<MyWork> SeeMyWork(int id_work, DateTime date)
        {
            using (ApplicationConfig db = new())
            {
                var worker = db.myWork.FromSql($"EXEC MyWork {id_work}, {date}").ToList();
                return worker;
            }
        }
        public List<MyWork> SeeMyAllWork(int id_work)
        {
            using (ApplicationConfig db = new())
            {
                var worker = db.myWork.FromSql($"EXEC SeelAllWork {id_work}").ToList();
                return worker;
            }
        }
        public List<CustomerStat> CustomerStats(int id_cus, ref decimal sprice)
        {
            var spr = new SqlParameter
            {
                ParameterName = "sum",
                SqlDbType = SqlDbType.Decimal,
                Direction = ParameterDirection.Output,
            };
            using (ApplicationConfig db = new())
            {
                var info = db.customerStat.FromSql($"EXEC Stat {id_cus}, {spr} OUTPUT").ToList();
                if(spr != null)
                {
                    sprice = (decimal)spr.Value;
                }
                return info;
            }
        }
        public List<CustomerStat> ServStats(int id_cus, ref decimal sprice, string name)
        {
            var spr = new SqlParameter
            {
                ParameterName = "sum",
                SqlDbType = SqlDbType.Decimal,
                Direction = ParameterDirection.Output,
            };
            using (ApplicationConfig db = new())
            {
                var info = db.customerStat.FromSql($"EXEC ServStat {id_cus}, {name} ,{spr} OUTPUT").ToList();
                if (spr.Value != DBNull.Value)
                {
                    sprice = (decimal)spr.Value;
                }
                else
                { sprice = 0; }
                return info;
            }
        }
        public List<WorkStat> WorkerStats(int id_worker, ref decimal sprice)
        {
            var spr = new SqlParameter
            {
                ParameterName = "sum",
                SqlDbType = SqlDbType.Decimal,
                Direction = ParameterDirection.Output,
            };
            using (ApplicationConfig db = new())
            {
                var info = db.workStat.FromSql($"EXEC WorkStat {id_worker}, {spr} OUTPUT").ToList();
                if (spr.Value != DBNull.Value)
                {
                    sprice = (decimal)spr.Value;
                }
                return info;
            }
        }
        public List<WorkStat> WorkerServStats(int id_worker, ref decimal sprice, string name)
        {
            var spr = new SqlParameter
            {
                ParameterName = "sum",
                SqlDbType = SqlDbType.Decimal,
                Direction = ParameterDirection.Output,
            };
            using (ApplicationConfig db = new())
            {
                var info = db.workStat.FromSql($"EXEC WorkStatService {id_worker}, {name} ,{spr} OUTPUT").ToList();
                if (spr.Value != DBNull.Value)
                {
                    sprice = (decimal)spr.Value;
                }
                else
                { sprice = 0; }
                return info;
            }
        }
        public SelectCustomer ReturnCusIdBirth(string name, string lastname, string phone)
        {

            using (ApplicationConfig db = new())
            {
                var queryable = db.selectCustomer.FromSql($"SELECT id_cus, birthday FROM Customers WHERE Cname = {name} OR  lastname = {lastname} OR  phone = {phone}").ToList();
                return queryable.FirstOrDefault();
            }
        }
        public bool UpdateWorkerData(string name, string lastname, string phone, DateTime birthday, int id_work)
        {
            if (CheckNumber(phone))
            {
                using (ApplicationConfig db = new())
                {
                    db.Database.ExecuteSql($"UPDATE SalonWorkers SET wname = {name}, wlastname = {lastname}, wphone = {phone} ,birthday = {birthday} WHERE id_work = {id_work}");
                }
                return true;
            }
            return false;
        }
        public List<SalonWorker> SelectWorker(int index)
        {
            using (ApplicationConfig db = new())
            {
                var worker = db.SalonWorkers.FromSql($"SELECT * FROM SalonWorkers WHERE id_work = {index}").ToList();
                return worker;
            }

        }
        public List<SalonWorkSelect> SelectAllWorker()
        {
            using (ApplicationConfig db = new())
            {
                var workers = db.salonWorkSelects.FromSql($"SELECT CONCAT(wname, ' ', wlastname, ', ', position) AS FullName, id_work FROM SalonWorkers").ToList();
                return workers;
            }

        }
        public List<GetAveragePrice> GetAveragePriceByWorker(int id_work)
        {
            using (ApplicationConfig db = new())
            {
                var inform = db.getAveragePriceByWorkers.FromSql($"EXEC GetAveragePriceByWorker {id_work}").ToList();
                return inform;
            }
        }
        public void DeleteWorker(int id_work)
        {
            using (ApplicationConfig db = new())
            {
                db.Database.ExecuteSql($"DELETE FROM SalonWorkers WHERE id_work = {id_work}");
                
            }
        }
        public List<SelectCustomerName> SelectCustomerNames()
        {

            using (ApplicationConfig db = new())
            {
                var customers = db.selectCustomerNames.FromSql($"SELECT CONCAT(Customers.Cname, ' ', Customers.lastname) AS FullName, id_cus FROM Customers").ToList();
                return customers;
            }
        }
        public List<GetAveragePrice> GetAveragePriceByCustomer(int id_cus)
        {
            using (ApplicationConfig db = new())
            {
                var inform = db.getAveragePriceByWorkers.FromSql($"EXEC GetAveragePriceByCustomer {id_cus}").ToList();
                return inform;
            }
        }
        public List<GetAveragePrice> GetAveragePriceByCity(int id_salon)
        {
            using (ApplicationConfig db = new())
            {
                var inform = db.getAveragePriceByWorkers.FromSql($"EXEC GetAveragePriceByCity {id_salon}").ToList();
                return inform;
            }
        }
        public void DeleteOrder(int id_order)
        {
            using (ApplicationConfig db = new())
            {
                db.Database.ExecuteSql($"DELETE FROM Orders WHERE id_ord = {id_order}");
            }
        }
        public void UpdateAllPrice(float procent)
        {
            using (ApplicationConfig db = new())
            {
                db.Database.ExecuteSql($"EXEC Update_Price {procent}");
            }
        }
        public void UpdatePrice(float procent, int id_serv)
        {
            using (ApplicationConfig db = new())
            {
                db.Database.ExecuteSql($"UPDATE Services SET price = (price * {procent}) WHERE id_serv = {id_serv}");
            }
        }
    }
}
