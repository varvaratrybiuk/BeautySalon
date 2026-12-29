using BeautySalonDB.Enum;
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
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<SalonLocation> SalonLocations => Set<SalonLocation>();
        public DbSet<SalonWorker> SalonWorkers => Set<SalonWorker>();
        public DbSet<Service> Services => Set<Service>();
        public DbSet<AppointmentService> AppointmentServices => Set<AppointmentService>();
        public DbSet<User> Users => Set<User>();
        public DbSet<WorkerSchedules> WorkerSchedules => Set<WorkerSchedules>();
        public DbSet<SalonSchedules> SalonSchedules => Set<SalonSchedules>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ConfigureCustomer(modelBuilder);
            ConfigureAppointment(modelBuilder);
            ConfigureAppointmentService(modelBuilder);
            ConfigureService(modelBuilder);
            ConfigureSalonWorker(modelBuilder);
            ConfigureSalonLocation(modelBuilder);
            ConfigureWorkerSchedules(modelBuilder);
            ConfigureSalonSchedules(modelBuilder);
            ConfigureUser(modelBuilder);
        }

        private static void ConfigureUser(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(user => user.Id);
                entity.Property(user => user.FirstName).HasMaxLength(25).IsRequired();
                entity.Property(user => user.LastName).HasMaxLength(50).IsRequired();
                entity.Property(user => user.PhoneNumber).HasMaxLength(50).IsRequired();
                entity.Property(user => user.BirthDate).IsRequired();
                entity.Property(user => user.PasswordHash).HasMaxLength(256);
                entity.Property(u => u.Role)
                    .HasConversion<string>()
                    .HasMaxLength(20)
                    .IsRequired();
            });

            modelBuilder.Entity<Customer>()
                .HasOne(c => c.User)
                .WithOne(u => u.Customer)
                .HasForeignKey<Customer>(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SalonWorker>()
                .HasOne(w => w.User)
                .WithOne(u => u.SalonWorker)
                .HasForeignKey<SalonWorker>(w => w.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        private static void ConfigureCustomer(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customers");
                entity.HasKey(customer => customer.Id);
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
                    .HasDefaultValue(AppointmentStatus.Booked)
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
                entity.Property(worker => worker.Position).HasMaxLength(150).IsRequired();
                entity.Property(worker => worker.SalonId).IsRequired();
                entity.Property(worker => worker.IsActive).HasDefaultValue(true).IsRequired();
                entity.HasOne(worker => worker.Location)
                    .WithMany(location => location.Workers)
                    .HasForeignKey(worker => worker.SalonId);
                entity.Navigation(worker => worker.Schedules)
                    .HasField("_schedules")
                    .UsePropertyAccessMode(PropertyAccessMode.Field);
                entity.HasMany(w => w.Services)
                    .WithMany(s => s.SalonWorkers)
                    .UsingEntity<Dictionary<string, object>>(
                        "WorkerServices",
                        r => r.HasOne<Service>().WithMany().HasForeignKey("ServiceId"),
                        l => l.HasOne<SalonWorker>().WithMany().HasForeignKey("SalonWorkerId"));
                entity.Navigation(worker => worker.AppointmentServices)
                    .HasField("_appointmentServices")
                    .UsePropertyAccessMode(PropertyAccessMode.Field);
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
                entity.Navigation(location => location.Schedules)
                    .HasField("_schedules")
                    .UsePropertyAccessMode(PropertyAccessMode.Field);
            });
        }

        private static void ConfigureWorkerSchedules(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WorkerSchedules>(entity =>
            {
                entity.ToTable("WorkerSchedules");
                entity.HasKey(ws => new { ws.SalonWorkerId, ws.DayOfWeek });
                entity.Property(ws => ws.StartTime).IsRequired();
                entity.Property(ws => ws.EndTime).IsRequired();
                entity.HasOne(ws => ws.Worker)
                    .WithMany(w => w.Schedules)
                    .HasForeignKey(ws => ws.SalonWorkerId);
            });
        }

        private static void ConfigureSalonSchedules(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SalonSchedules>(entity =>
            {
                entity.ToTable("SalonSchedules");
                entity.HasKey(ss => new { ss.SalonId, ss.DayOfWeek });
                entity.Property(ss => ss.StartTime).IsRequired();
                entity.Property(ss => ss.EndTime).IsRequired();
                entity.HasOne(ss => ss.Salon)
                    .WithMany(s => s.Schedules)
                    .HasForeignKey(ss => ss.SalonId);
            });
        }

    }
}
