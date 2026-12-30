using BeautySalon.Errors;
using BeautySalon.Errors.ErrorReasons;
using BeautySalon.Services;
using BeautySalon.ViewModels.ManagerViewModels;
using BeautySalonDB.Models;
using Moq;

namespace BeautySalonTests.ManagerTests
{
    public sealed class ManagerDeleteWorkerViewModelTests
    {
        [Fact]
        public async Task LoadCommand_WhenWorkerAndStatisticsLoad_SelectsWorker()
        {
            // Arrange
            var worker = User.CreateWorker(
                "Олена", "Коваль", "(050)-123-45-67", new DateOnly(1990, 3, 10).ToDateTime(default), 1, "Майстер", []).SalonWorker!;
            SetAutoProperty(worker, nameof(SalonWorker.Id), 17);
            var staffService = new Mock<IStaffManagementService>();
            staffService
                .Setup(service => service.GetWorkersAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IReadOnlyList<SalonWorker>>.Success([worker]));
            var salonService = new Mock<ISalonManagementService>();
            salonService
                .Setup(service => service.GetStatisticsDataAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<ManagerStatisticsData>.Success(
                    new ManagerStatisticsData(Array.Empty<Appointment>(), Array.Empty<SalonLocation>(), Array.Empty<Customer>())));
            var sut = new ManagerDeleteWorkerViewModel(staffService.Object, salonService.Object);

            // Act
            await sut.LoadCommand.ExecuteAsync(null);

            // Assert
            Assert.Same(worker, sut.SelectedWorker);
            Assert.Single(sut.Workers);
            Assert.Empty(sut.WorkersTable);
            Assert.Null(sut.ErrorMessage);
            Assert.False(sut.IsBusy);
        }

        [Fact]
        public async Task DeactivateCommand_WhenServiceSucceeds_ShowsSuccessAndReloadsWorkers()
        {
            // Arrange
            var worker = User.CreateWorker(
                "Олена", "Коваль", "(050)-123-45-67", new DateOnly(1990, 3, 10).ToDateTime(default), 1, "Майстер", []).SalonWorker!;
            SetAutoProperty(worker, nameof(SalonWorker.Id), 17);
            var staffService = new Mock<IStaffManagementService>();
            staffService
                .SetupSequence(service => service.GetWorkersAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IReadOnlyList<SalonWorker>>.Success([worker]))
                .ReturnsAsync(Result<IReadOnlyList<SalonWorker>>.Success(Array.Empty<SalonWorker>()));
            staffService
                .Setup(service => service.DeactivateWorkerAsync(17, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Success());
            var salonService = new Mock<ISalonManagementService>();
            salonService
                .Setup(service => service.GetStatisticsDataAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<ManagerStatisticsData>.Success(
                    new ManagerStatisticsData(Array.Empty<Appointment>(), Array.Empty<SalonLocation>(), Array.Empty<Customer>())));
            var sut = new ManagerDeleteWorkerViewModel(staffService.Object, salonService.Object);
            await sut.LoadCommand.ExecuteAsync(null);

            // Act
            await sut.DeactivateCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal("Працівника деактивовано.", sut.SuccessMessage);
            Assert.Empty(sut.Workers);
            Assert.Null(sut.SelectedWorker);
            staffService.Verify(service => service.DeactivateWorkerAsync(17, It.IsAny<CancellationToken>()), Times.Once);
            staffService.Verify(service => service.GetWorkersAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
        }

        [Fact]
        public async Task DeactivateCommand_WhenServiceReturnsFailure_ShowsError()
        {
            // Arrange
            var worker = User.CreateWorker(
                "Олена", "Коваль", "(050)-123-45-67", new DateOnly(1990, 3, 10).ToDateTime(default), 1, "Майстер", []).SalonWorker!;
            SetAutoProperty(worker, nameof(SalonWorker.Id), 17);
            var staffService = new Mock<IStaffManagementService>();
            staffService
                .Setup(service => service.DeactivateWorkerAsync(17, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Failure(StaffFailureReason.WorkerNotFound));
            var salonService = new Mock<ISalonManagementService>();
            var sut = new ManagerDeleteWorkerViewModel(staffService.Object, salonService.Object)
            {
                SelectedWorker = worker
            };

            // Act
            await sut.DeactivateCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(StaffFailureReason.WorkerNotFound.Message, sut.ErrorMessage);
            Assert.Null(sut.SuccessMessage);
            salonService.VerifyNoOtherCalls();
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
