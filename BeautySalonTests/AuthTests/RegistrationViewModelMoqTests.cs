using BeautySalon.Errors;
using BeautySalon.Errors.ErrorReasons;
using BeautySalon.Navigation;
using BeautySalon.Services;
using BeautySalon.ViewModels.AuthViewModels;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

namespace BeautySalonTests.AuthTests
{
    public sealed class RegistrationViewModelMoqTests
    {
        [Fact]
        public async Task Register_WhenFormIsEmpty_DoesNotCallServiceAndSetsErrors()
        {
            // Arrange
            var (sut, authMock, navMock) = CreateSut();

            // Act
            await sut.RegisterCommand.ExecuteAsync(null);

            // Assert
            Assert.True(sut.HasErrors);
            Assert.NotNull(sut[nameof(sut.FirstName)]);
            Assert.NotNull(sut[nameof(sut.LastName)]);
            Assert.NotNull(sut[nameof(sut.PhoneNumber)]);
            Assert.NotNull(sut[nameof(sut.BirthDate)]);
            Assert.NotNull(sut[nameof(sut.Password)]);
            authMock.VerifyNoOtherCalls();
            navMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Register_WhenPhoneIsInvalid_DoesNotCallServiceAndSetsPhoneError()
        {
            // Arrange
            var (sut, authMock, navMock) = CreateSut();
            FillValidFields(sut);
            sut.PhoneNumber = "123";

            // Act
            await sut.RegisterCommand.ExecuteAsync(null);

            // Assert
            Assert.True(sut.HasErrors);
            Assert.NotNull(sut[nameof(sut.PhoneNumber)]);
            authMock.VerifyNoOtherCalls();
            navMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Register_WhenBirthDateIsInvalid_DoesNotCallServiceAndSetsBirthDateError()
        {
            // Arrange
            var (sut, authMock, navMock) = CreateSut();
            FillValidFields(sut);
            sut.BirthDate = DateTime.Today.AddDays(1);

            // Act
            await sut.RegisterCommand.ExecuteAsync(null);

            // Assert
            Assert.True(sut.HasErrors);
            Assert.NotNull(sut[nameof(sut.BirthDate)]);
            authMock.VerifyNoOtherCalls();
            navMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Register_WhenServiceReturnsFailure_SetsErrorAndDoesNotNavigate()
        {
            // Arrange
            var (sut, authMock, navMock) = CreateSut();
            FillValidFields(sut);

            authMock
                .Setup(x => x.RegisterCustomerAsync(It.IsAny<RegisterCustomerRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Failure(AuthFailureReason.PhoneAlreadyExists));

            // Act
            await sut.RegisterCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(AuthFailureReason.PhoneAlreadyExists.Message, sut.ErrorMessage);
            authMock.Verify(x => x.RegisterCustomerAsync(
                It.IsAny<RegisterCustomerRequest>(), It.IsAny<CancellationToken>()), Times.Once);
            navMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Register_WhenDbUpdateExceptionThrown_SetsFriendlyErrorAndDoesNotNavigate()
        {
            // Arrange
            var (sut, authMock, navMock) = CreateSut();
            FillValidFields(sut);

            authMock
                .Setup(x => x.RegisterCustomerAsync(It.IsAny<RegisterCustomerRequest>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new FakeDbUpdateException());

            // Act
            await sut.RegisterCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal("Не вдалося зареєструвати користувача. Cпробуйте ще раз.", sut.ErrorMessage);
            navMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Register_WhenServiceIsCancelled_PropagatesCancellationAndDoesNotNavigate()
        {
            // Arrange
            var (sut, authMock, navMock) = CreateSut();
            FillValidFields(sut);

            authMock
                .Setup(x => x.RegisterCustomerAsync(It.IsAny<RegisterCustomerRequest>(), It.IsAny<CancellationToken>()))
                .Returns(Task.FromCanceled<Result>(new CancellationToken(canceled: true)));

            // Act & Assert
            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => sut.RegisterCommand.ExecuteAsync(null));
            navMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Register_WhenValid_TrimsNamesAndNavigatesToLogin()
        {
            // Arrange
            var (sut, authMock, navMock) = CreateSut();
            FillValidFields(sut);
            sut.FirstName = "  Марія  ";
            sut.LastName = "  Іваненко  ";

            authMock
                .Setup(x => x.RegisterCustomerAsync(It.IsAny<RegisterCustomerRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Success());

            // Act
            await sut.RegisterCommand.ExecuteAsync(null);

            // Assert
            Assert.Null(sut.ErrorMessage);
            authMock.Verify(x => x.RegisterCustomerAsync(
                It.Is<RegisterCustomerRequest>(request =>
                    request.FirstName == "Марія" &&
                    request.LastName == "Іваненко" &&
                    request.PhoneNumber == sut.PhoneNumber &&
                    request.BirthDate == sut.BirthDate &&
                    request.Password == sut.Password),
                It.IsAny<CancellationToken>()), Times.Once);
            navMock.Verify(x => x.Navigate(), Times.Once);
        }

        [Fact]
        public async Task Register_WhenPasswordIsWeak_DoesNotCallServiceAndSetsPasswordError()
        {
            // Arrange
            var (sut, authMock, navMock) = CreateSut();
            FillValidFields(sut);
            sut.Password = "weak";

            // Act
            await sut.RegisterCommand.ExecuteAsync(null);

            // Assert
            Assert.True(sut.HasErrors);
            Assert.NotNull(sut[nameof(sut.Password)]);
            authMock.VerifyNoOtherCalls();
            navMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Register_WhenUserEditsFieldAfterError_ClearsErrorMessage()
        {
            // Arrange
            var (sut, authMock, _) = CreateSut();
            FillValidFields(sut);

            authMock
                .Setup(x => x.RegisterCustomerAsync(It.IsAny<RegisterCustomerRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Failure(AuthFailureReason.PhoneAlreadyExists));

            await sut.RegisterCommand.ExecuteAsync(null);
            Assert.Equal(AuthFailureReason.PhoneAlreadyExists.Message, sut.ErrorMessage);

            // Act
            sut.PhoneNumber = "+380 67-999-88-77";

            // Assert
            Assert.Null(sut.ErrorMessage);
        }

        private static void FillValidFields(RegistrationViewModel sut)
        {
            sut.FirstName = "Марія";
            sut.LastName = "Іваненко";
            sut.PhoneNumber = "+380 50-123-45-67";
            sut.BirthDate = new DateOnly(2000, 5, 15).ToDateTime(default);
            sut.Password = "Secret123!";
        }

        private static (
            RegistrationViewModel Sut,
            Mock<IAuthenticationService> AuthMock,
            Mock<INavigator<LoginViewModel>> NavMock) CreateSut()
        {
            var authMock = new Mock<IAuthenticationService>();
            var navMock = new Mock<INavigator<LoginViewModel>>();

            var sut = new RegistrationViewModel(authMock.Object, navMock.Object);
            return (sut, authMock, navMock);
        }

        private sealed class FakeDbUpdateException : DbUpdateException;
        
    }
}
