using BeautySalon.Errors;
using BeautySalon.Errors.ErrorReasons;
using BeautySalon.Services;
using BeautySalon.ViewModels.ManagerViewModels;
using BeautySalonDB.Models;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace BeautySalonTests.ManagerTests
{
    public sealed class ManagerUpdatePriceViewModelTests
    {
        [Fact]
        public async Task ApplyCommand_WhenPercentageIsMissing_SetsValidationErrorWithoutUpdatingPrices()
        {
            // Arrange
            var salonService = new Mock<ISalonManagementService>();
            var sut = new ManagerUpdatePriceViewModel(salonService.Object)
            {
                ApplyToAll = true
            };

            // Act
            await sut.ApplyCommand.ExecuteAsync(null);

            // Assert
            Assert.True(sut.HasErrors);
            Assert.NotNull(sut[nameof(sut.Percentage)]);
            salonService.Verify(service => service.UpdatePricesAsync(
                It.IsAny<decimal>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task ApplyCommand_WhenApplyingToAllSucceeds_ShowsUpdatedCountAndRefreshesServices()
        {
            // Arrange
            var salonService = new Mock<ISalonManagementService>();
            salonService
                .SetupSequence(service => service.GetActiveServicesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IReadOnlyList<Service>>.Success([]))
                .ReturnsAsync(Result<IReadOnlyList<Service>>.Success([]));
            salonService
                .Setup(service => service.UpdatePricesAsync(10m, null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<int>.Success(3));
            var sut = new ManagerUpdatePriceViewModel(salonService.Object)
            {
                Percentage = "10",
                ApplyToAll = true
            };

            // Act
            await sut.ApplyCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal("Ціни оновлено для 3 послуг.", sut.SuccessMessage);
            Assert.Null(sut.ErrorMessage);
            salonService.Verify(service => service.UpdatePricesAsync(
                10m, null, It.IsAny<CancellationToken>()), Times.Once);
            salonService.Verify(service => service.GetActiveServicesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ApplyCommand_WhenNoServiceSelectedAndNotApplyingToAll_ShowsPrompt()
        {
            // Arrange
            var salonService = new Mock<ISalonManagementService>();
            var sut = new ManagerUpdatePriceViewModel(salonService.Object)
            {
                Percentage = "10",
                ApplyToAll = false
            };

            // Act
            await sut.ApplyCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal("Оберіть послугу або позначте застосування до всіх послуг.", sut.ErrorMessage);
            salonService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ApplyCommand_WhenApplyingToSingleService_PassesServiceIdPreservesSelectionAndRefreshes()
        {
            // Arrange
            var selected = CreateService(id: 5);
            var other = CreateService(id: 9);
            var refreshedSelected = CreateService(id: 5);
            var refreshedOther = CreateService(id: 9);

            var salonService = new Mock<ISalonManagementService>();
            salonService
                .Setup(service => service.UpdatePricesAsync(15m, 5, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<int>.Success(1));
            salonService
                .Setup(service => service.GetActiveServicesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IReadOnlyList<Service>>.Success([refreshedOther, refreshedSelected]));

            var sut = new ManagerUpdatePriceViewModel(salonService.Object)
            {
                ApplyToAll = false,
                Percentage = "15"
            };
            sut.Services.Add(other);
            sut.Services.Add(selected);
            sut.SelectedService = selected;

            // Act
            await sut.ApplyCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal("Ціни оновлено для 1 послуг.", sut.SuccessMessage);
            Assert.Null(sut.ErrorMessage);
            Assert.Same(refreshedSelected, sut.SelectedService);
            Assert.False(sut.IsBusy);

            salonService.Verify(
                service => service.UpdatePricesAsync(15m, 5, It.IsAny<CancellationToken>()),
                Times.Once);
            salonService.Verify(
                service => service.GetActiveServicesAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task ApplyCommand_WhenServiceReturnsFailure_SetsErrorAndDoesNotRefreshServices()
        {
            // Arrange
            var selected = CreateService(id: 5);
            var salonService = new Mock<ISalonManagementService>();
            salonService
                .Setup(service => service.UpdatePricesAsync(10m, 5, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<int>.Failure(SalonFailureReason.ManagerRequired));

            var sut = new ManagerUpdatePriceViewModel(salonService.Object)
            {
                ApplyToAll = false,
                SelectedService = selected,
                Percentage = "10"
            };

            // Act
            await sut.ApplyCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(SalonFailureReason.ManagerRequired.Message, sut.ErrorMessage);
            Assert.Null(sut.SuccessMessage);
            Assert.False(sut.IsBusy);

            salonService.Verify(
                service => service.GetActiveServicesAsync(It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Theory]
        [MemberData(nameof(ApplyExceptionCases))]
        public async Task ApplyCommand_WhenExceptionIsThrown_SetsExpectedErrorAndResetsBusy(
            Exception exception,
            string expectedErrorMessage)
        {
            // Arrange
            var salonService = new Mock<ISalonManagementService>();
            salonService
                .Setup(service => service.UpdatePricesAsync(10m, null, It.IsAny<CancellationToken>()))
                .ThrowsAsync(exception);

            var sut = new ManagerUpdatePriceViewModel(salonService.Object)
            {
                ApplyToAll = true,
                Percentage = "10"
            };

            // Act
            await sut.ApplyCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(expectedErrorMessage, sut.ErrorMessage);
            Assert.Null(sut.SuccessMessage);
            Assert.False(sut.IsBusy);
        }

        [Fact]
        public async Task PercentageChanged_ClearsSuccessAndErrorMessages()
        {
            // Arrange
            var salonService = new Mock<ISalonManagementService>();
            salonService
                .Setup(service => service.UpdatePricesAsync(10m, null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<int>.Success(2));
            salonService
                .Setup(service => service.GetActiveServicesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IReadOnlyList<Service>>.Success(Array.Empty<Service>()));

            var sut = new ManagerUpdatePriceViewModel(salonService.Object)
            {
                ApplyToAll = true,
                Percentage = "10"
            };

            await sut.ApplyCommand.ExecuteAsync(null);
            Assert.NotNull(sut.SuccessMessage);

            // Act
            sut.Percentage = "20";

            // Assert
            Assert.Null(sut.SuccessMessage);
            Assert.Null(sut.ErrorMessage);
        }

        public static TheoryData<Exception, string> ApplyExceptionCases() => new()
        {
            {
                new ArgumentOutOfRangeException(nameof(Service.Price)),
                "Результат зміни не може бути від'ємною ціною."
            },
            {
                new DbUpdateException("DB update failed"),
                "Не вдалося зберегти оновлені ціни."
            },
        };

        private static Service CreateService(int id)
        {
            var service = (Service)RuntimeHelpers.GetUninitializedObject(typeof(Service));
            var field = typeof(Service).GetField(
                "<Id>k__BackingField",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(field);
            field.SetValue(service, id);
            return service;
        }


    }
}
