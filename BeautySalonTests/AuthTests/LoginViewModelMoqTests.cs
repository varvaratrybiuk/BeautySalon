using BeautySalon.Errors;
using BeautySalon.Errors.ErrorReasons;
using BeautySalon.Navigation;
using BeautySalon.Services;
using BeautySalon.Stores;
using BeautySalon.ViewModels.AuthViewModels;
using BeautySalon.ViewModels.CustomerViewModels;
using BeautySalon.ViewModels.ManagerViewModels;
using BeautySalon.ViewModels.WorkerViewModels;
using BeautySalonDB.Enum;
using Moq;
using System.Data.Common;


namespace BeautySalonTests.AuthTests
{
    public sealed class LoginViewModelMoqTests
    {
        [Fact]
        public async Task LoginCommand_WithMissingRequiredFields_DoesNotCallAuthenticationService()
        {
            // Arrange
            var authenticationService = new Mock<IAuthenticationService>();
            var sut = new LoginViewModel(
                authenticationService.Object,
                Mock.Of<INavigator<CustomerWindowViewModel>>(),
                Mock.Of<INavigator<WorkerWindowViewModel>>(),
                Mock.Of<INavigator<ManagerWindowViewModel>>());

            // Act
            await sut.LoginCommand.ExecuteAsync(null);

            // Assert
            Assert.True(sut.HasErrors);
            Assert.NotNull(sut[nameof(sut.PhoneNumber)]);
            Assert.NotNull(sut[nameof(sut.Password)]);
            authenticationService.Verify(service => service.LoginAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Login_WhenPhoneIsInvalid_DoesNotCallServiceAndSetsError()
        {
            // Arrange
            var (sut, authMock, _, _, _) = CreateSut();
            sut.PhoneNumber = "123";
            sut.Password = "secret123";

            // Act
            await sut.LoginCommand.ExecuteAsync(null);

            // Assert
            Assert.True(sut.HasErrors);
            Assert.NotNull(sut[nameof(sut.PhoneNumber)]);
            authMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Login_WhenPasswordIsEmpty_DoesNotCallServiceAndSetsError()
        {
            // Arrange
            var (sut, authMock, _, _, _) = CreateSut();
            sut.PhoneNumber = "+380 50-123-45-67";
            sut.Password = string.Empty;

            // Act
            await sut.LoginCommand.ExecuteAsync(null);

            // Assert
            Assert.True(sut.HasErrors);
            Assert.NotNull(sut[nameof(sut.Password)]);
            authMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Login_WhenUserDoesNotExist_SetsErrorAndDoesNotNavigate()
        {
            // Arrange
            var (sut, authMock, customerNav, workerNav, managerNav) = CreateSut();
            sut.PhoneNumber = "+380 50-123-45-67";
            sut.Password = "secret123";

            authMock
                .Setup(x => x.LoginAsync(sut.PhoneNumber, sut.Password, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<AuthenticatedUser>.Failure(AuthFailureReason.InvalidCredentials));

            // Act
            await sut.LoginCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(AuthFailureReason.InvalidCredentials.Message, sut.ErrorMessage);
            VerifyNoNavigation(customerNav, workerNav, managerNav);
        }

        [Fact]
        public async Task Login_WhenPasswordIsWrong_SetsErrorAndDoesNotNavigate()
        {
            // Arrange
            var (sut, authMock, customerNav, workerNav, managerNav) = CreateSut();
            sut.PhoneNumber = "+380 50-123-45-67";
            sut.Password = "wrong-password";

            authMock
                .Setup(x => x.LoginAsync(sut.PhoneNumber, sut.Password, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<AuthenticatedUser>.Failure(AuthFailureReason.InvalidCredentials));

            // Act
            await sut.LoginCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(AuthFailureReason.InvalidCredentials.Message, sut.ErrorMessage);
            VerifyNoNavigation(customerNav, workerNav, managerNav);
        }

        [Theory]
        [InlineData(UserRole.Customer)]
        [InlineData(UserRole.Worker)]
        [InlineData(UserRole.Manager)]
        public async Task Login_WhenCredentialsAreValid_NavigatesToMatchingWindowByRole(UserRole role)
        {
            // Arrange
            var (sut, authMock, customerNav, workerNav, managerNav) = CreateSut();
            var user = new AuthenticatedUser(Id: 1, FullName: "Тест Користувач", Role: role);

            sut.PhoneNumber = "+380 50-123-45-67";
            sut.Password = "secret123";

            authMock
                .Setup(x => x.LoginAsync(sut.PhoneNumber, sut.Password, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<AuthenticatedUser>.Success(user));

            // Act
            await sut.LoginCommand.ExecuteAsync(null);

            // Assert
            Assert.Null(sut.ErrorMessage);

            switch (role)
            {
                case UserRole.Customer:
                    customerNav.Verify(x => x.Navigate(), Times.Once);
                    workerNav.VerifyNoOtherCalls();
                    managerNav.VerifyNoOtherCalls();
                    break;
                case UserRole.Worker:
                    workerNav.Verify(x => x.Navigate(), Times.Once);
                    customerNav.VerifyNoOtherCalls();
                    managerNav.VerifyNoOtherCalls();
                    break;
                case UserRole.Manager:
                    managerNav.Verify(x => x.Navigate(), Times.Once);
                    customerNav.VerifyNoOtherCalls();
                    workerNav.VerifyNoOtherCalls();
                    break;
            }
        }

        [Fact]
        public async Task Login_WhenAuthenticationServiceThrowsDbException_PropagatesException()
        {
            // Arrange
            var (sut, authMock, customerNav, workerNav, managerNav) = CreateSut();
            sut.PhoneNumber = "+380 50-123-45-67";
            sut.Password = "secret123";

            authMock
                .Setup(x => x.LoginAsync(sut.PhoneNumber, sut.Password, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new FakeDbException());

            // Act & Assert
            await Assert.ThrowsAsync<FakeDbException>(() => sut.LoginCommand.ExecuteAsync(null));
            Assert.Null(sut.ErrorMessage);
            VerifyNoNavigation(customerNav, workerNav, managerNav);
        }

        [Fact]
        public async Task Login_WhenUserEditsInputAfterError_ClearsErrorMessage()
        {
            // Arrange
            var (sut, authMock, _, _, _) = CreateSut();
            sut.PhoneNumber = "+380 50-123-45-67";
            sut.Password = "wrong";

            authMock
                .Setup(x => x.LoginAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<AuthenticatedUser>.Failure(AuthFailureReason.InvalidCredentials));

            await sut.LoginCommand.ExecuteAsync(null);
            Assert.NotNull(sut.ErrorMessage);

            // Act
            sut.Password = "new-attempt";

            // Assert
            Assert.Null(sut.ErrorMessage);
        }

        [Fact]
        public async Task Login_WhenAuthenticationIsCancelled_PropagatesCancellationAndDoesNotNavigate()
        {
            // Arrange
            var (sut, authMock, customerNav, workerNav, managerNav) = CreateSut();

            sut.PhoneNumber = "+380 50-123-45-67";
            sut.Password = "secret123";

            authMock
                .Setup(x => x.LoginAsync(sut.PhoneNumber, sut.Password, It.IsAny<CancellationToken>()))
                .Returns(Task.FromCanceled<Result<AuthenticatedUser>>(new CancellationToken(canceled: true)));

            // Act & Assert
            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => sut.LoginCommand.ExecuteAsync(null));
            VerifyNoNavigation(customerNav, workerNav, managerNav);
        }


        private static (
            LoginViewModel Sut,
            Mock<IAuthenticationService> AuthMock,
            Mock<INavigator<CustomerWindowViewModel>> CustomerNav,
            Mock<INavigator<WorkerWindowViewModel>> WorkerNav,
            Mock<INavigator<ManagerWindowViewModel>> ManagerNav) CreateSut()
        {
            var authMock = new Mock<IAuthenticationService>();
            var customerNav = new Mock<INavigator<CustomerWindowViewModel>>();
            var workerNav = new Mock<INavigator<WorkerWindowViewModel>>();
            var managerNav = new Mock<INavigator<ManagerWindowViewModel>>();

            var sut = new LoginViewModel(
                authMock.Object,
                customerNav.Object,
                workerNav.Object,
                managerNav.Object);

            return (sut, authMock, customerNav, workerNav, managerNav);
        }

        private static void VerifyNoNavigation(
            Mock<INavigator<CustomerWindowViewModel>> customerNav,
            Mock<INavigator<WorkerWindowViewModel>> workerNav,
            Mock<INavigator<ManagerWindowViewModel>> managerNav)
        {
            customerNav.VerifyNoOtherCalls();
            workerNav.VerifyNoOtherCalls();
            managerNav.VerifyNoOtherCalls();
        }

        private sealed class FakeDbException : DbException;
    }
}
