using BeautySalon.Errors;
using BeautySalon.Errors.ErrorReasons;
using BeautySalon.Services;
using BeautySalon.ViewModels;
using BeautySalon.ViewModels.CustomerViewModels;
using BeautySalonDB.Models;
using Moq;

namespace BeautySalonTests.CustomerTests
{
    public sealed class DeleteOrderViewModelTests
    {
        [Fact]
        public async Task LoadCommand_WhenServiceReturnsFailure_SetsErrorAndClearsAppointments()
        {
            // Arrange
            var appointmentService = new Mock<IAppointmentService>();
            appointmentService
                .Setup(service => service.GetCustomerAppointmentsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IReadOnlyList<Appointment>>.Failure(AppointmentFailureReason.CustomerRequired));
            var sut = new DeleteOrderViewModel(appointmentService.Object);

            // Act
            await sut.LoadCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(AppointmentFailureReason.CustomerRequired.Message, sut.ErrorMessage);
            Assert.Empty(sut.Appointments);
            Assert.False(sut.IsBusy);
        }

        [Fact]
        public void CancelCommand_WhenSelectedAppointmentIsNull_IsDisabled()
        {
            // Arrange
            var appointmentService = new Mock<IAppointmentService>();
            var sut = new DeleteOrderViewModel(appointmentService.Object)
            {
                SelectedAppointment = null
            };

            // Act & Assert
            Assert.False(sut.CancelCommand.CanExecute(null));
            appointmentService.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(BeautySalonDB.Enum.AppointmentStatus.Completed)]
        [InlineData(BeautySalonDB.Enum.AppointmentStatus.Cancelled)]
        public void CancelCommand_WhenAppointmentStatusCannotBeCancelled_IsDisabled(
            BeautySalonDB.Enum.AppointmentStatus status)
        {
            // Arrange
            var appointmentService = new Mock<IAppointmentService>();
            var sut = new DeleteOrderViewModel(appointmentService.Object)
            {
                SelectedAppointment = new CustomerAppointmentRow(
                    42, DateTime.Today.AddDays(1), "Стрижка", "Перукар", 35m, status)
            };

            // Act & Assert
            Assert.False(sut.CancelCommand.CanExecute(null));
            appointmentService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task SelectedAppointmentChanged_ClearsSuccessAndErrorMessages()
        {
            // Arrange
            var appointmentService = new Mock<IAppointmentService>();
            appointmentService
                .Setup(service => service.CancelCustomerAppointmentAsync(42, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Success());
            appointmentService
                .Setup(service => service.GetCustomerAppointmentsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IReadOnlyList<Appointment>>.Success(Array.Empty<Appointment>()));

            var sut = new DeleteOrderViewModel(appointmentService.Object)
            {
                SelectedAppointment = new CustomerAppointmentRow(
                    42, DateTime.Today.AddDays(1), "Стрижка", "Перукар", 35m,
                    BeautySalonDB.Enum.AppointmentStatus.Booked)
            };

            await sut.CancelCommand.ExecuteAsync(null);
            Assert.NotNull(sut.SuccessMessage);

            // Act
            sut.SelectedAppointment = new CustomerAppointmentRow(
                43, DateTime.Today.AddDays(2), "Манікюр", "Майстер", 25m,
                BeautySalonDB.Enum.AppointmentStatus.Booked);

            // Assert
            Assert.Null(sut.SuccessMessage);
            Assert.Null(sut.ErrorMessage);
        }

        [Fact]
        public async Task CancelCommand_WhenCancellationSucceeds_ClearsSelectionAndRefreshesAppointments()
        {
            // Arrange
            var appointmentService = new Mock<IAppointmentService>();
            appointmentService
                .Setup(service => service.CancelCustomerAppointmentAsync(42, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Success());
            appointmentService
                .Setup(service => service.GetCustomerAppointmentsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IReadOnlyList<Appointment>>.Success(Array.Empty<Appointment>()));
            var sut = new DeleteOrderViewModel(appointmentService.Object)
            {
                SelectedAppointment = new CustomerAppointmentRow(
                    42, DateTime.Today.AddDays(1), "Стрижка", "Перукар", 35m,
                    BeautySalonDB.Enum.AppointmentStatus.Booked)
            };

            // Act
            await sut.CancelCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal("Запис успішно скасовано.", sut.SuccessMessage);
            Assert.Null(sut.ErrorMessage);
            Assert.Null(sut.SelectedAppointment);
            Assert.Empty(sut.Appointments);
            appointmentService.Verify(service => service.CancelCustomerAppointmentAsync(
                42, It.IsAny<CancellationToken>()), Times.Once);
            appointmentService.Verify(service => service.GetCustomerAppointmentsAsync(
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CancelCommand_WhenServiceRejectsCancellation_ShowsErrorAndRefreshesAppointments()
        {
            // Arrange
            var appointmentService = new Mock<IAppointmentService>();
            appointmentService
                .Setup(service => service.CancelCustomerAppointmentAsync(42, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Failure(AppointmentFailureReason.CannotCancel));
            appointmentService
                .Setup(service => service.GetCustomerAppointmentsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IReadOnlyList<Appointment>>.Success(Array.Empty<Appointment>()));
            var sut = new DeleteOrderViewModel(appointmentService.Object)
            {
                SelectedAppointment = new CustomerAppointmentRow(
                    42, DateTime.Today.AddDays(1), "Стрижка", "Перукар", 35m,
                    BeautySalonDB.Enum.AppointmentStatus.Booked)
            };

            // Act
            await sut.CancelCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(AppointmentFailureReason.CannotCancel.Message, sut.ErrorMessage);
            Assert.Null(sut.SuccessMessage);
            Assert.NotNull(sut.SelectedAppointment);
            appointmentService.Verify(service => service.GetCustomerAppointmentsAsync(
                It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
