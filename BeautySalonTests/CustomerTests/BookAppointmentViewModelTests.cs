using System.Reflection;
using System.Runtime.CompilerServices;
using BeautySalon.Errors;
using BeautySalon.Errors.ErrorReasons;
using BeautySalon.Services;
using BeautySalon.ViewModels.CustomerViewModels;
using BeautySalonDB.Models;
using Moq;

namespace BeautySalonTests.CustomerTests
{
    public sealed class BookAppointmentViewModelTests
    {
        [Fact]
        public async Task SubmitCommand_WhenRequiredFieldsAreMissing_SetsValidationErrorsAndDoesNotBook()
        {
            // Arrange
            var appointmentService = new Mock<IAppointmentService>();
            var sut = new BookAppointmentViewModel(appointmentService.Object);

            // Act
            await sut.SubmitCommand.ExecuteAsync(null);

            // Assert
            Assert.True(sut.HasErrors);
            Assert.NotNull(sut[nameof(sut.SelectedLocation)]);
            Assert.NotNull(sut[nameof(sut.SelectedWorker)]);
            Assert.NotNull(sut[nameof(sut.SelectedService)]);
            Assert.NotNull(sut[nameof(sut.StartTime)]);
            appointmentService.Verify(service => service.BookForCustomerAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task LoadCommand_WhenOptionsCannotBeLoaded_SetsErrorAndResetsBusy()
        {
            // Arrange
            var appointmentService = new Mock<IAppointmentService>();
            appointmentService
                .Setup(service => service.GetCustomerBookingOptionsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<AppointmentBookingOptions>.Failure(AppointmentFailureReason.CustomerRequired));
            var sut = new BookAppointmentViewModel(appointmentService.Object);

            // Act
            await sut.LoadCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(AppointmentFailureReason.CustomerRequired.Message, sut.ErrorMessage);
            Assert.False(sut.IsBusy);
            Assert.Empty(sut.Locations);
            Assert.Empty(sut.Services);
        }

        [Fact]
        public async Task SubmitCommand_WhenBookingSucceeds_BooksSelectedSlotAndSetsSuccessMessage()
        {
            // Arrange
            var appointmentService = new Mock<IAppointmentService>();
            appointmentService
                .Setup(service => service.GetCustomerBookingAvailabilityAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
                    It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<CustomerBookingAvailability>.Success(
                    new CustomerBookingAvailability("09:00-17:00", "09:00-18:00", ["23:59"])));
            appointmentService
                .Setup(service => service.BookForCustomerAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
                    It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Success());
            var sut = new BookAppointmentViewModel(appointmentService.Object);
            var service = CreateService(id: 5);
            var date = DateTime.Today.AddDays(1);
            sut.SelectedLocation = new SalonLocationOption(2, "Київ, Хрещатик 1");
            sut.SelectedService = service;
            sut.AppointmentDate = date;
            sut.SelectedWorker = new SalonWorkerOption(17, 2, "Тест Майстер", "Майстер", [5]);

            // Act
            await sut.SubmitCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal("Запис успішно створено.", sut.SuccessMessage);
            Assert.Null(sut.ErrorMessage);
            appointmentService.Verify(service => service.BookForCustomerAsync(
                2, 17, 5, date.Date.AddHours(23).AddMinutes(59), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SubmitCommand_WhenBookingIsRejected_ShowsServiceErrorAndDoesNotSetSuccessMessage()
        {
            // Arrange
            var appointmentService = new Mock<IAppointmentService>();
            appointmentService
                .Setup(service => service.GetCustomerBookingAvailabilityAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
                    It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<CustomerBookingAvailability>.Success(
                    new CustomerBookingAvailability("09:00-17:00", "09:00-18:00", ["23:59"])));
            appointmentService
                .Setup(service => service.BookForCustomerAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
                    It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Failure(AppointmentFailureReason.TimeUnavailable));
            var sut = new BookAppointmentViewModel(appointmentService.Object);
            var date = DateTime.Today.AddDays(1);
            sut.SelectedLocation = new SalonLocationOption(2, "Київ, Хрещатик 1");
            sut.SelectedService = CreateService(id: 5);
            sut.AppointmentDate = date;
            sut.SelectedWorker = new SalonWorkerOption(17, 2, "Тест Майстер", "Майстер", [5]);

            // Act
            await sut.SubmitCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(AppointmentFailureReason.TimeUnavailable.Message, sut.ErrorMessage);
            Assert.Null(sut.SuccessMessage);
            appointmentService.Verify(service => service.BookForCustomerAsync(
                2, 17, 5, date.Date.AddHours(23).AddMinutes(59), It.IsAny<CancellationToken>()), Times.Once);
        }

        
        private static Service CreateService(int id)
        {
            var service = (Service)RuntimeHelpers.GetUninitializedObject(typeof(Service));
            var idField = typeof(Service).GetField(
                "<Id>k__BackingField",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(idField);
            idField.SetValue(service, id);
            return service;
        }
    }
}
