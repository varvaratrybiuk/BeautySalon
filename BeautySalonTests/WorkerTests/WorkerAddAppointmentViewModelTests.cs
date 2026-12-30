using BeautySalon.Errors;
using BeautySalon.Services;
using BeautySalon.ViewModels.WorkerViewModels;
using BeautySalonDB.Models;
using Moq;
using System.Reflection;

namespace BeautySalonTests.WorkerTests
{
    public sealed class WorkerAddAppointmentViewModelTests
    {
        [Fact]
        public async Task SubmitCommand_WhenRequiredFieldsAreMissing_DoesNotCallBookingService()
        {
            // Arrange
            var appointmentService = new Mock<IAppointmentService>();
            var sut = new WorkerAddAppointmentViewModel(appointmentService.Object);

            // Act
            await sut.SubmitCommand.ExecuteAsync(null);

            // Assert
            Assert.True(sut.HasErrors);
            Assert.NotNull(sut[nameof(sut.SelectedService)]);
            Assert.NotNull(sut[nameof(sut.CustomerPhoneNumber)]);
            Assert.NotNull(sut[nameof(sut.StartTime)]);
            appointmentService.Verify(service => service.BookForWorkerAsync(
                It.IsAny<string>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task LoadCommand_WhenServicesLoad_SelectsFirstServiceAndLoadsAvailability()
        {
            // Arrange
            var service = CreateService(8);
            var appointmentService = new Mock<IAppointmentService>();
            appointmentService
                .Setup(service => service.GetWorkerServicesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IReadOnlyList<Service>>.Success([service]));
            appointmentService
                .Setup(service => service.GetWorkerBookingAvailabilityAsync(
                    8, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<CustomerBookingAvailability>.Success(
                    new CustomerBookingAvailability("09:00-17:00", "09:00-18:00", ["23:59"])));
            var sut = new WorkerAddAppointmentViewModel(appointmentService.Object);

            // Act
            await sut.LoadCommand.ExecuteAsync(null);

            // Assert
            Assert.Same(service, sut.SelectedService);
            Assert.Single(sut.Services);
            Assert.Equal(new[] { "23:59" }, sut.AvailableSlots);
            Assert.True(sut.CanSelectTime);
        }

        [Fact]
        public async Task SubmitCommand_WhenBookingSucceeds_ClearsCustomerPhoneAndShowsSuccess()
        {
            // Arrange
            var service = CreateService(8);
            var appointmentService = new Mock<IAppointmentService>();
            appointmentService
                .Setup(item => item.GetWorkerBookingAvailabilityAsync(
                    It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<CustomerBookingAvailability>.Success(
                    new CustomerBookingAvailability("09:00-17:00", "09:00-18:00", ["23:59"])));
            appointmentService
                .Setup(item => item.BookForWorkerAsync(
                    It.IsAny<string>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Success());
            var sut = new WorkerAddAppointmentViewModel(appointmentService.Object)
            {
                SelectedService = service,
                AppointmentDate = DateTime.Today.AddDays(1),
                CustomerPhoneNumber = "+380 50-123-45-67",
                StartTime = "23:59"
            };

            // Act
            await sut.SubmitCommand.ExecuteAsync(null);

            // Assert
            appointmentService.Verify(item => item.BookForWorkerAsync(
                "+380 50-123-45-67", 8,
                DateTime.Today.AddDays(1).AddHours(23).AddMinutes(59),
                It.IsAny<CancellationToken>()), Times.Once);
            Assert.Equal("Запис успішно створено.", sut.SuccessMessage);
            Assert.Equal(string.Empty, sut.CustomerPhoneNumber);
        }

        [Fact]
        public async Task SubmitCommand_WhenCustomerPhoneIsInvalid_DoesNotCallBookingService()
        {
            // Arrange
            var service = CreateService(8);
            var appointmentService = new Mock<IAppointmentService>();
            appointmentService
                .Setup(item => item.GetWorkerBookingAvailabilityAsync(
                    It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<CustomerBookingAvailability>.Success(
                    new CustomerBookingAvailability("09:00-17:00", "09:00-18:00", ["23:59"])));

            var sut = new WorkerAddAppointmentViewModel(appointmentService.Object)
            {
                SelectedService = service,
                AppointmentDate = DateTime.Today.AddDays(1),
                CustomerPhoneNumber = "123",
                StartTime = "23:59"
            };

            // Act
            await sut.SubmitCommand.ExecuteAsync(null);

            // Assert
            Assert.True(sut.HasErrors);
            Assert.NotNull(sut[nameof(sut.CustomerPhoneNumber)]);
            appointmentService.Verify(item => item.BookForWorkerAsync(
                It.IsAny<string>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task LoadCommand_WhenNoSlotsAvailable_DisablesTimeSelectionAndClearsStartTime()
        {
            // Arrange
            var service = CreateService(8);
            var appointmentService = new Mock<IAppointmentService>();
            appointmentService
                .Setup(item => item.GetWorkerServicesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IReadOnlyList<Service>>.Success([service]));
            appointmentService
                .Setup(item => item.GetWorkerBookingAvailabilityAsync(
                    8, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<CustomerBookingAvailability>.Success(
                    new CustomerBookingAvailability("09:00-17:00", "09:00-18:00", [])));

            var sut = new WorkerAddAppointmentViewModel(appointmentService.Object)
            {
                StartTime = "10:00"
            };

            // Act
            await sut.LoadCommand.ExecuteAsync(null);

            // Assert
            Assert.Empty(sut.AvailableSlots);
            Assert.False(sut.CanSelectTime);
            Assert.True(string.IsNullOrEmpty(sut.StartTime));
        }

        [Fact]
        public async Task SelectionChange_ReloadsAvailabilityForNewServiceAndDate()
        {
            // Arrange
            var firstService = CreateService(8);
            var secondService = CreateService(12);
            var initialDate = new DateOnly(2027, 1, 10).ToDateTime(default);
            var nextDate = new DateOnly(2027, 1, 11).ToDateTime(default);

            var appointmentService = new Mock<IAppointmentService>();
            appointmentService
                .Setup(item => item.GetWorkerServicesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IReadOnlyList<Service>>.Success([firstService, secondService]));
            appointmentService
                .Setup(item => item.GetWorkerBookingAvailabilityAsync(
                    It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<CustomerBookingAvailability>.Success(
                    new CustomerBookingAvailability("09:00-17:00", "09:00-18:00", ["11:00"])));

            var sut = new WorkerAddAppointmentViewModel(appointmentService.Object)
            {
                AppointmentDate = initialDate
            };

            await sut.LoadCommand.ExecuteAsync(null);

            // Act
            sut.SelectedService = secondService;
            sut.AppointmentDate = nextDate;
            await Task.Yield();

            // Assert
            appointmentService.Verify(item => item.GetWorkerBookingAvailabilityAsync(
                8, initialDate, It.IsAny<CancellationToken>()), Times.Once);
            appointmentService.Verify(item => item.GetWorkerBookingAvailabilityAsync(
                12, initialDate, It.IsAny<CancellationToken>()), Times.Once);
            appointmentService.Verify(item => item.GetWorkerBookingAvailabilityAsync(
                12, nextDate, It.IsAny<CancellationToken>()), Times.Once);
        }

        private static Service CreateService(int id)
        {
            var service = (Service)Activator.CreateInstance(typeof(Service), nonPublic: true)!;
            var backingField = typeof(Service).GetField(
                "<Id>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(backingField);
            backingField.SetValue(service, id);
            return service;
        }
    }
}
