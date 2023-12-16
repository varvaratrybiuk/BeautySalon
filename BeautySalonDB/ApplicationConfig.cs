using BeautySalonDB.Models;
using BeautySalonDB.Procedures;
using BeautySalonDB.Select;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonDB
{
    public class ApplicationConfig : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Salon_Location> Salon_Locations { get; set; }
        public DbSet<SalonWorker> SalonWorkers { get; set; }
        public DbSet<Work> Works { get; set; }
        
        public DbSet<InitializateUserCutomer> initializateUserCutomers { get; set; }

        public DbSet<InitializateUserWorker> initializateUserWorkers { get; set; }

        public DbSet<SelectLocation> selectLocations { get; set; }
        public DbSet<SeeMyOrders> seeMyOrders { get; set; }
        public DbSet<CustomerStat> customerStat { get; set; }
        public DbSet<MyWork> myWork { get; set; }
        public DbSet<WorkStat> workStat { get; set; }

        public DbSet<SelectService> selectServices { get; set; }
        public DbSet<SalonWorkSelect> salonWorkSelects { get; set; }
        public DbSet<SelectCustomer> selectCustomer { get; set; }
        public DbSet<GetAveragePrice> getAveragePriceByWorkers { get; set; }
        public DbSet<SelectCustomerName> selectCustomerNames { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-M0R9TCP;Database=BeautySalon;Trusted_Connection=True;TrustServerCertificate=true;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>()
                .HasMany(o => o.orders)
                .WithOne(o => o.customer)
                .HasForeignKey(o => o.id_cus).IsRequired();
            modelBuilder.Entity<Salon_Location>()
                .HasMany(l => l.workers)
                .WithOne(l => l.location)
                .HasForeignKey(l => l.id_salon).IsRequired();
            modelBuilder.Entity<SalonWorker>()
                .HasMany(w => w.works)
                .WithOne(w => w.worker)
                .HasForeignKey(w => w.id_work).IsRequired();
            modelBuilder.Entity<Service>()
                .HasMany(w => w.works)
                .WithOne(w => w.service)
                .HasForeignKey(w => w.id_serv).IsRequired();
            modelBuilder.Entity<Order>()
                .HasMany(w => w.works)
                .WithOne(w => w.order)
                .HasForeignKey(w => w.id_ord).IsRequired();
            modelBuilder.Entity<InitializateUserCutomer>().HasNoKey();
            modelBuilder.Entity<InitializateUserWorker>().HasNoKey();
            modelBuilder.Entity<SelectLocation>().HasNoKey();
            modelBuilder.Entity<SeeMyOrders>().HasNoKey();
            modelBuilder.Entity<MyWork>().HasNoKey();
            modelBuilder.Entity<CustomerStat>().HasNoKey();
            modelBuilder.Entity<SelectService>().HasNoKey();
            modelBuilder.Entity<SalonWorkSelect>().HasNoKey();
            modelBuilder.Entity<WorkStat>().HasNoKey();
            modelBuilder.Entity<SelectCustomer>().HasNoKey();    
            modelBuilder.Entity<GetAveragePrice>().HasNoKey();
            modelBuilder.Entity<SelectCustomerName>().HasNoKey();
            
        }

    }
}
