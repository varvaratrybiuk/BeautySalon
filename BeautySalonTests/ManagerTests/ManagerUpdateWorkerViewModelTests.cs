using BeautySalon.Errors;
using BeautySalon.Services;
using BeautySalon.ViewModels.ManagerViewModels;
using BeautySalonDB.Models;
using Moq;

namespace BeautySalonTests.ManagerTests
{
    public sealed class ManagerUpdateWorkerViewModelTests
    {
        [Fact]
        public async Task LoadCommand_WhenWorkersLoad_SelectsFirstWorkerAndPopulatesEditor()
        {
            // Arrange
            var service = CreateService(8);
            var worker = User.CreateWorker(
                "Олена", "Коваль", "(050)-123-45-67", new DateOnly(1990, 3, 10).ToDateTime(default), 1, "Майстер", [service]).SalonWorker!;
            SetAutoProperty(worker, nameof(SalonWorker.Id), 17);
            var staffService = new Mock<IStaffManagementService>();
            staffService
                .Setup(item => item.GetCreationOptionsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<StaffCreationOptions>.Success(
                    new StaffCreationOptions(Array.Empty<SalonLocation>(), [service])));
            staffService
                .Setup(item => item.GetWorkersAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IReadOnlyList<SalonWorker>>.Success([worker]));
            var sut = new ManagerUpdateWorkerViewModel(staffService.Object);

            // Act
            await sut.LoadCommand.ExecuteAsync(null);

            // Assert
            Assert.Same(worker, sut.SelectedWorker);
            Assert.Equal("Олена", sut.FirstName);
            Assert.Equal("Коваль", sut.LastName);
            Assert.Equal("(050)-123-45-67", sut.PhoneNumber);
            Assert.Equal(new DateOnly(1990, 3, 10).ToDateTime(default), sut.BirthDate);
            Assert.Single(sut.ServiceOptions);
            Assert.True(sut.ServiceOptions[0].IsSelected);
            Assert.False(sut.IsBusy);
        }

        [Fact]
        public async Task SaveCommand_WhenNoWorkerIsSelected_SetsValidationErrorsWithoutSaving()
        {
            // Arrange
            var staffService = new Mock<IStaffManagementService>();
            var sut = new ManagerUpdateWorkerViewModel(staffService.Object);

            // Act
            await sut.SaveCommand.ExecuteAsync(null);

            // Assert
            Assert.True(sut.HasErrors);
            Assert.NotNull(sut[nameof(sut.SelectedWorker)]);
            staffService.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData("", "Коваль", "(050)-123-45-67", nameof(ManagerUpdateWorkerViewModel.FirstName))]
        [InlineData("Олена", "", "(050)-123-45-67", nameof(ManagerUpdateWorkerViewModel.LastName))]
        [InlineData("Олена", "Коваль", "123", nameof(ManagerUpdateWorkerViewModel.PhoneNumber))]
        public async Task SaveCommand_WhenEditorFieldIsInvalid_SetsValidationErrorWithoutSaving(
        string firstName,
        string lastName,
        string phoneNumber,
        string expectedInvalidProperty)
        {
            // Arrange
            var service = CreateService(8);
            var worker = User.CreateWorker(
                "Олена", "Коваль", "(050)-123-45-67", new DateOnly(1990, 3, 10).ToDateTime(default), 1, "Майстер", [service]).SalonWorker!;
            SetAutoProperty(worker, nameof(SalonWorker.Id), 17);

            var staffService = new Mock<IStaffManagementService>();
            staffService
                .Setup(item => item.GetCreationOptionsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<StaffCreationOptions>.Success(
                    new StaffCreationOptions(Array.Empty<SalonLocation>(), [service])));
            staffService
                .Setup(item => item.GetWorkersAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IReadOnlyList<SalonWorker>>.Success([worker]));

            var sut = new ManagerUpdateWorkerViewModel(staffService.Object);
            await sut.LoadCommand.ExecuteAsync(null);

            sut.FirstName = firstName;
            sut.LastName = lastName;
            sut.PhoneNumber = phoneNumber;

            // Act
            await sut.SaveCommand.ExecuteAsync(null);

            // Assert
            Assert.True(sut.HasErrors);
            Assert.NotNull(sut[expectedInvalidProperty]);
            staffService.Verify(
                item => item.UpdateWorkerAsync(
                    It.IsAny<UpdateWorkerRequest>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task SelectedWorkerChanged_RepopulatesEditorAndClearsMessages()
        {
            // Arrange
            var haircut = CreateService(8);
            var manicure = CreateService(12);

            var firstWorker = User.CreateWorker(
                "Олена", "Коваль", "(050)-123-45-67", new DateOnly(1990, 3, 10).ToDateTime(default), 1, "Перукар", [haircut]).SalonWorker!;
            SetAutoProperty(firstWorker, nameof(SalonWorker.Id), 17);

            var secondWorker = User.CreateWorker(
                "Ірина", "Мельник", "(067)-987-65-43", new DateOnly(1995, 7, 22).ToDateTime(default), 2, "Майстер манікюру", [manicure]).SalonWorker!;
            SetAutoProperty(secondWorker, nameof(SalonWorker.Id), 24);

            var staffService = new Mock<IStaffManagementService>();
            staffService
                .Setup(item => item.GetCreationOptionsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<StaffCreationOptions>.Success(
                    new StaffCreationOptions([], [haircut, manicure])));
            staffService
                .Setup(item => item.GetWorkersAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IReadOnlyList<SalonWorker>>.Success([firstWorker, secondWorker]));

            var sut = new ManagerUpdateWorkerViewModel(staffService.Object);
            await sut.LoadCommand.ExecuteAsync(null);

            // Act
            sut.SelectedWorker = secondWorker;

            // Assert
            Assert.Equal("Ірина", sut.FirstName);
            Assert.Equal("Мельник", sut.LastName);
            Assert.Equal("(067)-987-65-43", sut.PhoneNumber);
            Assert.Equal(new DateOnly(1995, 7, 22).ToDateTime(default), sut.BirthDate);

            var manicureOption = sut.ServiceOptions.Single(option => option.Service.Id == 12);
            var haircutOption = sut.ServiceOptions.Single(option => option.Service.Id == 8);
            Assert.True(manicureOption.IsSelected);
            Assert.False(haircutOption.IsSelected);
            Assert.Null(sut.ErrorMessage);
            Assert.Null(sut.SuccessMessage);
        }

        [Fact]
        public async Task SaveCommand_WhenServiceSucceeds_UpdatesWorkerShowsSuccessAndReloadsList()
        {
            // Arrange
            var haircut = CreateService(8);
            var manicure = CreateService(12);

            var worker = User.CreateWorker(
                "Олена", "Коваль", "(050)-123-45-67", new DateOnly(1990, 3, 10).ToDateTime(default), 1, "Перукар", [haircut]).SalonWorker!;
            SetAutoProperty(worker, nameof(SalonWorker.Id), 17);

            var updatedWorker = User.CreateWorker(
                "Олена", "Ковальчук", "(050)-111-22-33", new DateOnly(1990, 3, 10).ToDateTime(default), 2, "Топ-майстер", [manicure]).SalonWorker!;
            SetAutoProperty(updatedWorker, nameof(SalonWorker.Id), 17);

            var staffService = new Mock<IStaffManagementService>();
            staffService
                .Setup(item => item.GetCreationOptionsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<StaffCreationOptions>.Success(
                    new StaffCreationOptions(Array.Empty<SalonLocation>(), [haircut, manicure])));
            staffService
                .SetupSequence(item => item.GetWorkersAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IReadOnlyList<SalonWorker>>.Success([worker]))
                .ReturnsAsync(Result<IReadOnlyList<SalonWorker>>.Success([updatedWorker]));
            staffService
                .Setup(item => item.UpdateWorkerAsync(
                    It.Is<UpdateWorkerRequest>(request =>
                        request.WorkerId == 17 &&
                        request.FirstName == "Олена" &&
                        request.LastName == "Ковальчук" &&
                        request.PhoneNumber == "(050)-111-22-33" &&
                        request.BirthDate == new DateOnly(1990, 3, 10).ToDateTime(default) &&
                        request.ServiceIds.SequenceEqual(new[] { 12 }) &&
                        request.Schedules.Count == 1),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Success());

            var sut = new ManagerUpdateWorkerViewModel(staffService.Object);
            await sut.LoadCommand.ExecuteAsync(null);

            sut.LastName = "Ковальчук";
            sut.PhoneNumber = "(050)-111-22-33";
            sut.ScheduleDays[0].IsWorking = true;
            sut.ServiceOptions.Single(o => o.Service.Id == 8).IsSelected = false;
            sut.ServiceOptions.Single(o => o.Service.Id == 12).IsSelected = true;

            // Act
            await sut.SaveCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal("Дані працівника успішно оновлено.", sut.SuccessMessage);
            Assert.Null(sut.ErrorMessage);
            Assert.False(sut.IsBusy);
            Assert.Same(updatedWorker, sut.SelectedWorker);
            staffService.Verify(
                item => item.UpdateWorkerAsync(
                    It.Is<UpdateWorkerRequest>(request =>
                        request.WorkerId == 17 &&
                        request.FirstName == "Олена" &&
                        request.LastName == "Ковальчук" &&
                        request.PhoneNumber == "(050)-111-22-33" &&
                        request.BirthDate == new DateOnly(1990, 3, 10).ToDateTime(default) &&
                        request.ServiceIds.SequenceEqual(new[] { 12 }) &&
                        request.Schedules.Count == 1),
                    It.IsAny<CancellationToken>()),
                Times.Once);
            staffService.Verify(item => item.GetWorkersAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
        }

        private static Service CreateService(int id)
        {
            var service = (Service)Activator.CreateInstance(typeof(Service), nonPublic: true)!;
            SetAutoProperty(service, nameof(Service.Id), id);
            return service;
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
