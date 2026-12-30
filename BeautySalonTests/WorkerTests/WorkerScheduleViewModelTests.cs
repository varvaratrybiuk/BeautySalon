using BeautySalon.Errors;
using BeautySalon.Guards;
using BeautySalon.Services;
using BeautySalon.ViewModels;
using BeautySalon.ViewModels.WorkerViewModels;
using BeautySalonDB.Models;
using Moq;

namespace BeautySalonTests.WorkerTests
{
    public sealed class WorkerScheduleViewModelTests
    {
        [Fact]
        public async Task LoadCommand_WhenSessionIsMissing_SetsErrorAndClearsSchedule()
        {
            // Arrange
            var sessionGuard = new Mock<ISessionGuard>();
            sessionGuard
                .Setup(guard => guard.EnsureWorkerAsync(
                    It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(SessionGuardResult<SalonWorker>.Fail("Увійдіть як працівник, щоб виконати цю дію."));
            var appointmentService = new Mock<IAppointmentService>();
            var sut = new WorkerScheduleViewModel(sessionGuard.Object, appointmentService.Object);

            // Act
            await sut.LoadCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal("Увійдіть як працівник, щоб виконати цю дію.", sut.ErrorMessage);
            Assert.Empty(sut.Appointments);
            Assert.Empty(sut.BusyDates);
            Assert.False(sut.IsBusy);
            appointmentService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task CompleteCommand_WhenSelectedBookingIsPast_CompletesAndRefreshesSchedule()
        {
            // Arrange
            var sessionGuard = new Mock<ISessionGuard>();
            var worker = User.CreateWorker("Тест", "Майстер", "(050)-123-45-67", new DateOnly(1990, 1, 1).ToDateTime(default), 1, "Майстер", []).SalonWorker!;
            SetAutoProperty(worker, nameof(SalonWorker.Id), 17);
            sessionGuard
                .Setup(guard => guard.EnsureWorkerAsync(
                    It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(SessionGuardResult<SalonWorker>.Success(worker));

            var appointmentService = new Mock<IAppointmentService>();
            appointmentService
                .Setup(service => service.GetWorkerAppointmentsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IReadOnlyList<Appointment>>.Success(Array.Empty<Appointment>()));
            appointmentService
                .Setup(service => service.CompleteWorkerAppointmentAsync(42, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Success());
            var sut = new WorkerScheduleViewModel(sessionGuard.Object, appointmentService.Object);
            await sut.LoadCommand.ExecuteAsync(null);
            sut.SelectedAppointment = new WorkerAppointmentRow(
                42, DateTime.Now.AddMinutes(-1), "Клієнт", "Стрижка", 500m,
                BeautySalonDB.Enum.AppointmentStatus.Booked);

            // Act
            Assert.True(sut.CompleteCommand.CanExecute(null));
            await sut.CompleteCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal("Запис позначено виконаним.", sut.SuccessMessage);
            Assert.Null(sut.ErrorMessage);
            Assert.Null(sut.SelectedAppointment);
            appointmentService.Verify(service => service.CompleteWorkerAppointmentAsync(
                42, It.IsAny<CancellationToken>()), Times.Once);
            appointmentService.Verify(service => service.GetWorkerAppointmentsAsync(
                It.IsAny<CancellationToken>()), Times.Exactly(2));
        }

        [Fact]
        public void CompleteCommand_WhenSelectedBookingIsInFuture_IsDisabled()
        {
            // Arrange
            var sessionGuard = new Mock<ISessionGuard>();
            var appointmentService = new Mock<IAppointmentService>();
            var sut = new WorkerScheduleViewModel(sessionGuard.Object, appointmentService.Object)
            {
                SelectedAppointment = new WorkerAppointmentRow(
                    42, DateTime.Now.AddHours(1), "Клієнт", "Стрижка", 500m,
                    BeautySalonDB.Enum.AppointmentStatus.Booked)
            };

            // Act & Assert
            Assert.False(sut.CompleteCommand.CanExecute(null));
        }

        private static void SetAutoProperty<T>(object instance, string propertyName, T value)
        {
            var backingField = instance.GetType().GetField(
                $"<{propertyName}>k__BackingField",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            Assert.NotNull(backingField);
            backingField.SetValue(instance, value);
        }
    }
}
