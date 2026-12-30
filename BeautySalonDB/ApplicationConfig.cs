using BeautySalonDB.Models;
using BeautySalonDB.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace BeautySalonDB
{
    public class ApplicationConfig : DbContext
    {
        public ApplicationConfig()
        {
        }

        public ApplicationConfig(DbContextOptions<ApplicationConfig> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Appointment> Orders => Set<Appointment>();
        public DbSet<SalonLocation> Salon_Locations => Set<SalonLocation>();
        public DbSet<SalonWorker> SalonWorkers => Set<SalonWorker>();
        public DbSet<Service> Services => Set<Service>();
        public DbSet<AppointmentService> AppointmentServices => Set<AppointmentService>();
       

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ConfigureCustomer(modelBuilder);
            ConfigureAppointment(modelBuilder);
            ConfigureAppointmentService(modelBuilder);
            ConfigureService(modelBuilder);
            ConfigureSalonWorker(modelBuilder);
            ConfigureSalonLocation(modelBuilder);
        }

        private static void ConfigureCustomer(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customers");
                entity.HasKey(customer => customer.Id);
                entity.Property(customer => customer.FirstName).HasMaxLength(25).IsRequired();
                entity.Property(customer => customer.LastName).HasMaxLength(50).IsRequired();
                entity.Property(customer => customer.PhoneNumber).HasMaxLength(50).IsRequired();
                entity.Property(customer => customer.BirthDate).IsRequired();
                entity.Property(customer => customer.PasswordHash).HasMaxLength(256);
                entity.Property(customer => customer.IsActive).HasDefaultValue(true).IsRequired();
                entity.HasMany(customer => customer.Appointments)
                    .WithOne(appointment => appointment.Customer)
                    .HasForeignKey(appointment => appointment.CustomerId);
                entity.Navigation(customer => customer.Appointments)
                    .HasField("_appointments")
                    .UsePropertyAccessMode(PropertyAccessMode.Field);
            });
        }

        private static void ConfigureAppointment(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.ToTable("Appointments");
                entity.HasKey(appointment => appointment.Id);
                entity.Property(appointment => appointment.CustomerId).IsRequired();
                entity.Property(appointment => appointment.StartTime).IsRequired();
                entity.Property(appointment => appointment.DiscountPercent).IsRequired();
                entity.Property(appointment => appointment.Status)
                    .HasMaxLength(20)
                    .HasDefaultValue("Booked")
                    .IsRequired();
                entity.HasMany(appointment => appointment.AppointmentServices)
                    .WithOne(appointmentService => appointmentService.Appointment)
                    .HasForeignKey(appointmentService => appointmentService.AppointmentId);
                entity.Navigation(appointment => appointment.AppointmentServices)
                    .HasField("_appointmentServices")
                    .UsePropertyAccessMode(PropertyAccessMode.Field);
                entity.Property(a => a.Status)
                    .HasConversion<string>()
                    .HasMaxLength(20);
            });
        }

        private static void ConfigureAppointmentService(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppointmentService>(entity =>
            {
                entity.ToTable("AppointmentServices");
                entity.HasKey(appointmentService => new
                {
                    appointmentService.AppointmentId,
                    appointmentService.ServiceId,
                    appointmentService.SalonWorkerId
                });
                entity.Property(appointmentService => appointmentService.Price)
                    .HasPrecision(10, 2);
                entity.HasOne(appointmentService => appointmentService.Service)
                    .WithMany(service => service.AppointmentServices)
                    .HasForeignKey(appointmentService => appointmentService.ServiceId);
                entity.HasOne(appointmentService => appointmentService.SalonWorker)
                    .WithMany(worker => worker.AppointmentServices)
                    .HasForeignKey(appointmentService => appointmentService.SalonWorkerId);
            });
        }

        private static void ConfigureService(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Service>(entity =>
            {
                entity.ToTable("Services");
                entity.HasKey(service => service.Id);
                entity.Property(service => service.Name).HasMaxLength(100).IsRequired();
                entity.Property(service => service.Price).HasPrecision(10, 2).IsRequired();
                entity.Property(service => service.Duration).HasColumnType("time(0)").IsRequired();
                entity.Property(service => service.IsActive).HasDefaultValue(true).IsRequired();
                entity.Navigation(service => service.AppointmentServices)
                    .HasField("_appointmentServices")
                    .UsePropertyAccessMode(PropertyAccessMode.Field);
            });
        }

        private static void ConfigureSalonWorker(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SalonWorker>(entity =>
            {
                entity.ToTable("SalonWorkers");
                entity.HasKey(worker => worker.Id);
                entity.Property(worker => worker.FirstName).HasMaxLength(25).IsRequired();
                entity.Property(worker => worker.LastName).HasMaxLength(50).IsRequired();
                entity.Property(worker => worker.PhoneNumber).HasMaxLength(50).IsRequired();
                entity.Property(worker => worker.Position).HasMaxLength(150).IsRequired();
                entity.Property(worker => worker.Birthday).IsRequired();
                entity.Property(worker => worker.SalonId).IsRequired();
                entity.Property(worker => worker.PasswordHash).HasMaxLength(256);
                entity.Property(worker => worker.IsActive).HasDefaultValue(true).IsRequired();
                entity.HasOne(worker => worker.Location)
                    .WithMany(location => location.Workers)
                    .HasForeignKey(worker => worker.SalonId);
                entity.Navigation(worker => worker.AppointmentServices)
                    .HasField("_appointmentServices")
                    .UsePropertyAccessMode(PropertyAccessMode.Field);
                entity.Property(w => w.Role)
                    .HasConversion<string>()
                    .HasMaxLength(20)
                    .HasDefaultValue(Enum.UserRole.Worker);
            });
        }

        private static void ConfigureSalonLocation(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SalonLocation>(entity =>
            {
                entity.ToTable("SalonLocations");
                entity.HasKey(location => location.Id);
                entity.Property(location => location.City).HasMaxLength(150).IsRequired();
                entity.Property(location => location.StreetName).HasMaxLength(50).IsRequired();
                entity.Property(location => location.PhoneNumber).HasMaxLength(50).IsRequired();
                entity.Property(location => location.Email).HasMaxLength(50).IsRequired();
                entity.Property(location => location.Rating).HasPrecision(3, 2).IsRequired();
                entity.Property(location => location.IsActive).HasDefaultValue(true).IsRequired();
                entity.Navigation(location => location.Workers)
                    .HasField("_workers")
                    .UsePropertyAccessMode(PropertyAccessMode.Field);
            });
        }

    }
}
