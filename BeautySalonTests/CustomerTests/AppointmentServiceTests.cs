using BeautySalon.Errors.ErrorReasons;
using BeautySalon.Guards;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using Moq;
using System.Reflection;

namespace BeautySalonTests.CustomerTests
{
    public sealed class AppointmentServiceTests
    {
        [Fact]
        public async Task BookForCustomerAsync_WhenCustomerSessionIsMissing_ReturnsFailureWithoutRepositoryCalls()
        {
            // Arrange
            var (sut, appointmentRepository, locationRepository, workerRepository, serviceRepository, sessionGuard) = CreateSut();
            sessionGuard
                .Setup(guard => guard.EnsureCustomerAsync(
                    It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(SessionGuardResult<Customer>.Fail("Увійдіть як клієнт, щоб виконати цю дію."));

            // Act
            var result = await sut.BookForCustomerAsync(1, 2, 3, DateTime.Now.AddDays(1));

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(AppointmentFailureReason.CustomerRequired, result.Error);
            appointmentRepository.VerifyNoOtherCalls();
            locationRepository.VerifyNoOtherCalls();
            workerRepository.VerifyNoOtherCalls();
            serviceRepository.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task BookForCustomerAsync_WhenStartTimeIsInPast_ReturnsInvalidTimeWithoutRepositoryCalls()
        {
            // Arrange
            var (sut, appointmentRepository, locationRepository, workerRepository, serviceRepository, sessionGuard) = CreateSut();
            sessionGuard
                .Setup(guard => guard.EnsureCustomerAsync(
                    It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(SessionGuardResult<Customer>.Success(
                    User.CreateCustomer("Марія", "Іваненко", "(050)-123-45-67", new DateOnly(1995, 6, 12).ToDateTime(default)).Customer!));

            // Act
            var result = await sut.BookForCustomerAsync(1, 2, 3, DateTime.Now.AddMinutes(-1));

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(AppointmentFailureReason.InvalidTime, result.Error);
            appointmentRepository.VerifyNoOtherCalls();
            locationRepository.VerifyNoOtherCalls();
            workerRepository.VerifyNoOtherCalls();
            serviceRepository.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task BookForCustomerAsync_WhenSelectionIsUnavailable_ReturnsFailureWithoutAddingAppointment()
        {
            // Arrange
            var (sut, appointmentRepository, locationRepository, workerRepository, serviceRepository, sessionGuard) = CreateSut();
            sessionGuard
                .Setup(guard => guard.EnsureCustomerAsync(
                    It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(SessionGuardResult<Customer>.Success(
                    User.CreateCustomer("Марія", "Іваненко", "(050)-123-45-67", new DateOnly(1995, 6, 12).ToDateTime(default)).Customer!));
            workerRepository
                .Setup(repository => repository.GetActiveAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Array.Empty<SalonWorker>());
            locationRepository
                .Setup(repository => repository.GetActiveAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Array.Empty<SalonLocation>());
            serviceRepository
                .Setup(repository => repository.GetActiveAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Array.Empty<BeautySalonDB.Models.Service>());

            // Act
            var result = await sut.BookForCustomerAsync(1, 2, 3, DateTime.Now.AddDays(1));

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(AppointmentFailureReason.InvalidSelection, result.Error);
            appointmentRepository.Verify(repository => repository.Add(It.IsAny<Appointment>()), Times.Never);
            appointmentRepository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            workerRepository.Verify(repository => repository.GetActiveAsync(It.IsAny<CancellationToken>()), Times.Once);
            locationRepository.Verify(repository => repository.GetActiveAsync(It.IsAny<CancellationToken>()), Times.Once);
            serviceRepository.Verify(repository => repository.GetActiveAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task BookForCustomerAsync_WhenWorkerHasDayOff_ReturnsFailure()
        {
            // Arrange
            var (sut, appointmentRepository, locationRepository, workerRepository, serviceRepository, sessionGuard) = CreateSut();
            var service = CreateService(id: 5);
            var location = CreateLocationWithSchedule(
                id: 1,
                (DateTime.Today.AddDays(1).DayOfWeek, TimeSpan.FromHours(9), TimeSpan.FromHours(18)));
            var workerUser = User.CreateWorker("Тест", "Майстер", "(050)-123-45-67", new DateTime(1990, 1, 1), 1, "Майстер", [service]);
            var worker = workerUser.SalonWorker!;
            SetAutoProperty(worker, nameof(SalonWorker.Id), 2);

            sessionGuard
                .Setup(guard => guard.EnsureCustomerAsync(
                    It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(SessionGuardResult<Customer>.Success(
                    User.CreateCustomer("Марія", "Іваненко", "(050)-123-45-67", new DateTime(1995, 6, 12)).Customer!));
            workerRepository
                .Setup(repository => repository.GetActiveAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync([worker]);
            locationRepository
                .Setup(repository => repository.GetActiveAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync([location]);
            serviceRepository
                .Setup(repository => repository.GetActiveAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync([service]);

            var startTime = DateTime.Today.AddDays(1).AddHours(10);

            // Act
            var result = await sut.BookForCustomerAsync(1, 2, 5, startTime);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(AppointmentFailureReason.WorkerUnavailable, result.Error);
            appointmentRepository.Verify(repository => repository.Add(It.IsAny<Appointment>()), Times.Never);
            appointmentRepository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            workerRepository.Verify(repository => repository.GetActiveAsync(It.IsAny<CancellationToken>()), Times.Once);
            locationRepository.Verify(repository => repository.GetActiveAsync(It.IsAny<CancellationToken>()), Times.Once);
            serviceRepository.Verify(repository => repository.GetActiveAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task BookForCustomerAsync_WhenSelectionIsValid_SavesAppointmentWithBirthdayDiscount()
        {
            // Arrange
            var (sut, appointmentRepository, locationRepository, workerRepository, serviceRepository, sessionGuard) = CreateSut();
            var appointmentDate = DateTime.Today.AddDays(1);
            var startTime = appointmentDate.AddHours(10);
            var service = CreateService(id: 5);
            service.UpdatePrice(100m);
            var location = CreateLocationWithSchedule(
                id: 1,
                (appointmentDate.DayOfWeek, TimeSpan.FromHours(9), TimeSpan.FromHours(18)));
            var workerUser = User.CreateWorker(
                "Тест", "Майстер", "(050)-123-45-67", new DateOnly(1990, 1, 1).ToDateTime(default), 1, "Майстер", [service]);
            var worker = workerUser.SalonWorker!;
            SetAutoProperty(worker, nameof(SalonWorker.Id), 2);
            worker.SetSchedules([
                ((BeautySalonDB.Enum.DayOfWeek)appointmentDate.DayOfWeek,
                    TimeSpan.FromHours(9), TimeSpan.FromHours(18))]);
            var customerUser = User.CreateCustomer(
                "Марія", "Іваненко", "(067)-123-45-67",
                new DateOnly(1990, appointmentDate.Month, appointmentDate.Day).ToDateTime(default));
            SetAutoProperty(customerUser.Customer!, nameof(Customer.Id), 11);
            Appointment? savedAppointment = null;

            sessionGuard
                .Setup(guard => guard.EnsureCustomerAsync(
                    It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(SessionGuardResult<Customer>.Success(customerUser.Customer!));
            workerRepository
                .Setup(repository => repository.GetActiveAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync([worker]);
            locationRepository
                .Setup(repository => repository.GetActiveAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync([location]);
            serviceRepository
                .Setup(repository => repository.GetActiveAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync([service]);
            appointmentRepository
                .Setup(repository => repository.IsWorkerBusyAsync(
                    2, startTime, startTime.AddMinutes(30), It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);
            appointmentRepository
                .Setup(repository => repository.Add(It.IsAny<Appointment>()))
                .Callback<Appointment>(appointment => savedAppointment = appointment);

            // Act
            var result = await sut.BookForCustomerAsync(1, 2, 5, startTime);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(savedAppointment);
            Assert.Equal(11, savedAppointment.CustomerId);
            Assert.Equal(startTime, savedAppointment.StartTime);
            Assert.Equal(5, savedAppointment.DiscountPercent);
            Assert.Equal(95m, Assert.Single(savedAppointment.AppointmentServices).Price);
            appointmentRepository.Verify(repository => repository.Add(savedAppointment), Times.Once);
            appointmentRepository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        private static Service CreateService(int id)
        {
            var service = (Service)Activator.CreateInstance(typeof(Service), nonPublic: true)!;
            SetAutoProperty(service, nameof(Service.Id), id);
            SetAutoProperty(service, nameof(Service.Duration), new TimeOnly(0, 30));
            return service;
        }

        private static SalonLocation CreateLocationWithSchedule(
            int id,
            (System.DayOfWeek Day, TimeSpan Start, TimeSpan End) schedule)
        {
            var location = (SalonLocation)Activator.CreateInstance(typeof(SalonLocation), nonPublic: true)!;
            SetAutoProperty(location, nameof(SalonLocation.Id), id);

            var schedulesField = typeof(SalonLocation).GetField("_schedules", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(schedulesField);
            var schedules = Assert.IsType<List<SalonSchedules>>(schedulesField.GetValue(location));
            var salonSchedule = (SalonSchedules)Activator.CreateInstance(typeof(SalonSchedules), nonPublic: true)!;
            SetAutoProperty(salonSchedule, nameof(SalonSchedules.DayOfWeek), (BeautySalonDB.Enum.DayOfWeek)schedule.Day);
            SetAutoProperty(salonSchedule, nameof(SalonSchedules.StartTime), schedule.Start);
            SetAutoProperty(salonSchedule, nameof(SalonSchedules.EndTime), schedule.End);
            schedules.Add(salonSchedule);

            return location;
        }

        private static void SetAutoProperty<T>(object instance, string propertyName, T value)
        {
            var backingField = instance.GetType().GetField(
                $"<{propertyName}>k__BackingField",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(backingField);
            backingField.SetValue(instance, value);
        }

        private static (
            BeautySalon.Services.AppointmentService Sut,
            Mock<IAppointmentRepository> AppointmentRepository,
            Mock<ISalonLocationRepository> LocationRepository,
            Mock<ISalonWorkerRepository> WorkerRepository,
            Mock<IServiceRepository> ServiceRepository,
            Mock<ISessionGuard> SessionGuard) CreateSut()
        {
            var appointmentRepository = new Mock<IAppointmentRepository>();
            var locationRepository = new Mock<ISalonLocationRepository>();
            var workerRepository = new Mock<ISalonWorkerRepository>();
            var serviceRepository = new Mock<IServiceRepository>();
            var userRepository = new Mock<IUserRepository>();
            var sessionGuard = new Mock<ISessionGuard>();
            var sut = new BeautySalon.Services.AppointmentService(
                appointmentRepository.Object,
                locationRepository.Object,
                workerRepository.Object,
                serviceRepository.Object,
                userRepository.Object,
                sessionGuard.Object);

            return (sut, appointmentRepository, locationRepository, workerRepository, serviceRepository, sessionGuard);
        }

    }
}
