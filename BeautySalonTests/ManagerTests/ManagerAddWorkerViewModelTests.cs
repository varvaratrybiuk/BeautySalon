using BeautySalon.Errors;
using BeautySalon.Errors.ErrorReasons;
using BeautySalon.Services;
using BeautySalon.ViewModels.ManagerViewModels;
using BeautySalonDB.Models;
using Moq;
using System.Reflection;

namespace BeautySalonTests.ManagerTests
{
    public sealed class ManagerAddWorkerViewModelTests
    {
        [Fact]
        public async Task CreateCommand_WhenRequiredFieldsAreMissing_SetsValidationErrorsWithoutCallingService()
        {
            // Arrange
            var staffService = new Mock<IStaffManagementService>();
            var sut = new ManagerAddWorkerViewModel(staffService.Object);

            // Act
            await sut.CreateCommand.ExecuteAsync(null);

            // Assert
            Assert.True(sut.HasErrors);
            Assert.NotNull(sut[nameof(sut.FirstName)]);
            Assert.NotNull(sut[nameof(sut.LastName)]);
            Assert.NotNull(sut[nameof(sut.PhoneNumber)]);
            Assert.NotNull(sut[nameof(sut.InitialPassword)]);
            Assert.NotNull(sut[nameof(sut.Position)]);
            Assert.NotNull(sut[nameof(sut.BirthDate)]);
            Assert.NotNull(sut[nameof(sut.SelectedLocation)]);
            staffService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task LoadCommand_WhenServiceReturnsFailure_SetsErrorAndResetsBusy()
        {
            // Arrange
            var staffService = new Mock<IStaffManagementService>();
            staffService
                .Setup(service => service.GetCreationOptionsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<StaffCreationOptions>.Failure(SalonFailureReason.ManagerRequired));
            var sut = new ManagerAddWorkerViewModel(staffService.Object);

            // Act
            await sut.LoadCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(SalonFailureReason.ManagerRequired.Message, sut.ErrorMessage);
            Assert.False(sut.IsBusy);
            Assert.Empty(sut.Locations);
            Assert.Empty(sut.ServiceOptions);
        }

        [Fact]
        public async Task CreateCommand_WhenInputIsValid_CallsServiceShowsSuccessAndClearsForm()
        {
            // Arrange
            var staffService = new Mock<IStaffManagementService>();
            var location = CreateLocation(2);
            var selectedService = CreateServiceOption(5, isSelected: true);
            var unselectedService = CreateServiceOption(8, isSelected: false);

            staffService
                .Setup(service => service.AddWorkerAsync(
                    It.IsAny<AddWorkerRequest>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Success());

            var sut = CreateValidSut(staffService.Object, location, [selectedService, unselectedService]);

            // Act
            await sut.CreateCommand.ExecuteAsync(null);

            // Assert
            staffService.Verify(service => service.AddWorkerAsync(
                It.Is<AddWorkerRequest>(req =>
                    req.FirstName == "Олена" &&
                    req.LastName == "Коваль" &&
                    req.PhoneNumber == "(050)-123-45-67" &&
                    req.Position == "Перукар" &&
                    req.SalonId == 2 &&
                    req.ServiceIds.SequenceEqual(new[] { 5 }) &&
                    req.Schedules.Count == 1),
                It.IsAny<CancellationToken>()), Times.Once);

            Assert.False(sut.IsBusy);
            Assert.Null(sut.ErrorMessage);
            Assert.Equal("Працівника успішно додано.", sut.SuccessMessage);
            Assert.Equal(string.Empty, sut.FirstName);
            Assert.Equal(string.Empty, sut.LastName);
            Assert.Equal(string.Empty, sut.PhoneNumber);
            Assert.Equal(string.Empty, sut.InitialPassword);
            Assert.True(selectedService.IsSelected);
        }

        [Fact]
        public async Task CreateCommand_WhenServiceReturnsFailure_ShowsErrorAndPreservesFormData()
        {
            // Arrange
            var staffService = new Mock<IStaffManagementService>();
            var location = CreateLocation(2);
            var selectedService = CreateServiceOption(5, isSelected: true);

            staffService
                .Setup(service => service.AddWorkerAsync(
                    It.IsAny<AddWorkerRequest>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Failure(StaffFailureReason.PhoneAlreadyExists));

            var sut = CreateValidSut(staffService.Object, location, [selectedService]);

            // Act
            await sut.CreateCommand.ExecuteAsync(null);

            // Assert
            Assert.False(sut.IsBusy);
            Assert.Null(sut.SuccessMessage);
            Assert.Equal(StaffFailureReason.PhoneAlreadyExists.Message, sut.ErrorMessage);
            Assert.Equal("Олена", sut.FirstName);
            Assert.Equal("Коваль", sut.LastName);
            Assert.Equal("+380 50-123-45-67", sut.PhoneNumber);
            Assert.True(selectedService.IsSelected);
        }

        [Theory]
        [InlineData("123", "StrongPass1!", 1998, nameof(ManagerAddWorkerViewModel.PhoneNumber))]
        [InlineData("+380 50-123-45-67", "12", 1998, nameof(ManagerAddWorkerViewModel.InitialPassword))]
        [InlineData("+380 50-123-45-67", "StrongPass1!", 2030, nameof(ManagerAddWorkerViewModel.BirthDate))]
        public async Task CreateCommand_WhenSingleFieldIsInvalid_SetsErrorWithoutCallingService(
            string phone,
            string password,
            int birthYear,
            string expectedPropertyWithError)
        {
            // Arrange
            var staffService = new Mock<IStaffManagementService>();
            var location = CreateLocation(2);
            var selectedService = CreateServiceOption(5, isSelected: true);

            var sut = CreateValidSut(staffService.Object, location, [selectedService]);
            sut.PhoneNumber = phone;
            sut.InitialPassword = password;
            sut.BirthDate = new DateOnly(birthYear, 5, 10).ToDateTime(default);

            // Act
            await sut.CreateCommand.ExecuteAsync(null);

            // Assert
            Assert.True(sut.HasErrors);
            Assert.NotNull(sut[expectedPropertyWithError]);
            staffService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task CreateCommand_WhenNoServicesSelected_ShowsValidationErrorWithoutCallingService()
        {
            // Arrange
            var staffService = new Mock<IStaffManagementService>();
            var location = CreateLocation(2);
            var firstService = CreateServiceOption(5, isSelected: false);
            var secondService = CreateServiceOption(8, isSelected: false);

            var sut = CreateValidSut(staffService.Object, location, [firstService, secondService]);

            // Act
            await sut.CreateCommand.ExecuteAsync(null);

            // Assert
            Assert.False(sut.IsBusy);
            Assert.Null(sut.SuccessMessage);
            Assert.False(string.IsNullOrWhiteSpace(sut.ErrorMessage));
            staffService.VerifyNoOtherCalls();
        }

        private static ManagerAddWorkerViewModel CreateValidSut(
            IStaffManagementService staffService,
            SalonLocation location,
            IEnumerable<ServiceSelectionOption> serviceOptions)
        {
            var sut = new ManagerAddWorkerViewModel(staffService)
            {
                FirstName = "Олена",
                LastName = "Коваль",
                PhoneNumber = "+380 50-123-45-67",
                InitialPassword = "StrongPass1!",
                Position = "Перукар",
                BirthDate = new DateOnly(1998, 5, 10).ToDateTime(default),
                SelectedLocation = location
            };

            sut.ScheduleDays[0].IsWorking = true;
            sut.Locations.Add(location);
            foreach (var option in serviceOptions)
            {
                sut.ServiceOptions.Add(option);
            }

            return sut;
        }

        private static SalonLocation CreateLocation(int id)
        {
            var location = (SalonLocation)Activator.CreateInstance(typeof(SalonLocation), nonPublic: true)!;
            SetAutoProperty(location, nameof(SalonLocation.Id), id);
            return location;
        }

        private static ServiceSelectionOption CreateServiceOption(int id, bool isSelected)
        {
            var service = (Service)Activator.CreateInstance(
                typeof(Service), nonPublic: true)!;
            SetAutoProperty(service, nameof(Service.Id), id);
            var option = new ServiceSelectionOption(service) { IsSelected = isSelected };
            return option;
        }

        private static void SetAutoProperty<T>(object instance, string propertyName, T value)
        {
            var backingField = instance.GetType().GetField(
                $"<{propertyName}>k__BackingField",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(backingField);
            backingField.SetValue(instance, value);
        }
    }
}
