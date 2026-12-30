using BeautySalon.Errors;
using BeautySalon.Errors.ErrorReasons;
using BeautySalon.Services;
using BeautySalon.Stores;
using BeautySalon.ViewModels.CustomerViewModels;
using BeautySalonDB.Enum;
using BeautySalonDB.Models;
using Moq;

namespace BeautySalonTests.CustomerTests
{
    public sealed class ChangeInfoViewModelTests
    {
        [Fact]
        public async Task LoadCommand_WhenProfileLoads_PopulatesFieldsAndResetsBusy()
        {
            // Arrange
            var customerService = new Mock<ICustomerService>();
            var birthDate = new DateOnly(1995, 6, 12).ToDateTime(default);
            var user = User.CreateCustomer("Марія", "Іваненко", "(050)-123-45-67", birthDate);
            customerService
                .Setup(service => service.GetCurrentProfileAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<User>.Success(user));
            var sut = new ChangeInfoViewModel(customerService.Object);

            // Act
            await sut.LoadCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal("Марія", sut.FirstName);
            Assert.Equal("Іваненко", sut.LastName);
            Assert.Equal("(050)-123-45-67", sut.PhoneNumber);
            Assert.Equal(birthDate, sut.BirthDate);
            Assert.False(sut.IsBusy);
            Assert.Null(sut.ErrorMessage);
        }

        [Fact]
        public async Task SaveCommand_WhenFieldsAreInvalid_DoesNotCallCustomerService()
        {
            // Arrange
            var customerService = new Mock<ICustomerService>();
            var sut = new ChangeInfoViewModel(customerService.Object);

            // Act
            await sut.SaveCommand.ExecuteAsync(null);

            // Assert
            Assert.True(sut.HasErrors);
            Assert.NotNull(sut[nameof(sut.FirstName)]);
            Assert.NotNull(sut[nameof(sut.LastName)]);
            Assert.NotNull(sut[nameof(sut.PhoneNumber)]);
            Assert.NotNull(sut[nameof(sut.BirthDate)]);
            customerService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task SaveCommand_WhenProfileUpdateSucceeds_NormalizesPhoneAndSetsSuccessMessage()
        {
            // Arrange
            var customerService = new Mock<ICustomerService>();
            var sut = new ChangeInfoViewModel(customerService.Object)
            {
                FirstName = "Марія",
                LastName = "Іваненко",
                PhoneNumber = "+380 50-123-45-67",
                BirthDate = new DateOnly(1995, 6, 12).ToDateTime(default)
            };
            var authenticatedUser = new AuthenticatedUser(1, "Марія Іваненко", UserRole.Customer);
            customerService
                .Setup(service => service.UpdateCurrentProfileAsync(
                    It.IsAny<UpdateCustomerProfileRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<AuthenticatedUser>.Success(authenticatedUser));

            // Act
            await sut.SaveCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal("Дані профілю успішно оновлено.", sut.SuccessMessage);
            Assert.Null(sut.ErrorMessage);
            customerService.Verify(service => service.UpdateCurrentProfileAsync(
                It.Is<UpdateCustomerProfileRequest>(request =>
                    request.FirstName == "Марія" &&
                    request.LastName == "Іваненко" &&
                    request.PhoneNumber == "(050)-123-45-67" &&
                    request.BirthDate == new DateOnly(1995, 6, 12).ToDateTime(default)),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SaveCommand_WhenServiceReturnsFailure_ShowsErrorAndDoesNotSetSuccessMessage()
        {
            // Arrange
            var customerService = new Mock<ICustomerService>();
            var sut = new ChangeInfoViewModel(customerService.Object)
            {
                FirstName = "Марія",
                LastName = "Іваненко",
                PhoneNumber = "+380 50-123-45-67",
                BirthDate = new DateOnly(1995, 6, 12).ToDateTime(default)
            };
            customerService
                .Setup(service => service.UpdateCurrentProfileAsync(
                    It.IsAny<UpdateCustomerProfileRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<AuthenticatedUser>.Failure(CustomerFailureReason.PhoneAlreadyExists));

            // Act
            await sut.SaveCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(CustomerFailureReason.PhoneAlreadyExists.Message, sut.ErrorMessage);
            Assert.Null(sut.SuccessMessage);
        }
    }
}
