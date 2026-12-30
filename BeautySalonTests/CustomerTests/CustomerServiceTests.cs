using BeautySalon.Errors.ErrorReasons;
using BeautySalon.Guards;
using BeautySalon.Services;
using BeautySalon.Stores;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using Moq;

namespace BeautySalonTests.CustomerTests
{
    public sealed class CustomerServiceTests
    {
        [Fact]
        public async Task GetCurrentProfileAsync_WhenCustomerSessionIsMissing_ReturnsFailureWithoutRepositoryCall()
        {
            // Arrange
            var (sut, userRepository, sessionGuard, _) = CreateSut();
            sessionGuard
                .Setup(guard => guard.EnsureCustomerAsync(
                    It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(SessionGuardResult<Customer>.Fail("Увійдіть як клієнт, щоб виконати цю дію."));

            // Act
            var result = await sut.GetCurrentProfileAsync();

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(CustomerFailureReason.SessionRequired, result.Error);
            userRepository.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task GetCurrentProfileAsync_WhenProfileExists_ReturnsUserForSessionCustomer()
        {
            // Arrange
            var (sut, userRepository, sessionGuard, _) = CreateSut();
            var user = User.CreateCustomer("Марія", "Іваненко", "(050)-123-45-67", new DateOnly(1995, 6, 12).ToDateTime(default));
            SetAutoProperty(user.Customer!, nameof(Customer.UserId), 12);
            sessionGuard
                .Setup(guard => guard.EnsureCustomerAsync(
                    It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(SessionGuardResult<Customer>.Success(user.Customer!));
            userRepository
                .Setup(repository => repository.GetActiveCustomerByUserIdAsync(12, It.IsAny<CancellationToken>()))
                .ReturnsAsync(user);

            // Act
            var result = await sut.GetCurrentProfileAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Same(user, result.Value);
            userRepository.Verify(repository => repository.GetActiveCustomerByUserIdAsync(
                12, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateCurrentProfileAsync_WhenPhoneIsInvalid_ReturnsFailureWithoutSaving()
        {
            // Arrange
            var (sut, userRepository, sessionGuard, _) = CreateSut();
            sessionGuard
                .Setup(guard => guard.EnsureCustomerAsync(
                    It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(SessionGuardResult<Customer>.Success(
                    User.CreateCustomer("Марія", "Іваненко", "(050)-123-45-67", new DateOnly(1995, 6, 12).ToDateTime(default)).Customer!));

            // Act
            var result = await sut.UpdateCurrentProfileAsync(
                new UpdateCustomerProfileRequest("Марія", "Іваненко", "123", new DateOnly(1995, 6, 12).ToDateTime(default)));

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(CustomerFailureReason.InvalidPhoneNumber, result.Error);
            userRepository.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task UpdateCurrentProfileAsync_WhenPhoneIsAlreadyInUse_ReturnsFailureWithoutSaving()
        {
            // Arrange
            var (sut, userRepository, sessionGuard, _) = CreateSut();
            var user = User.CreateCustomer("Марія", "Іваненко", "(050)-123-45-67", new DateTime(1995, 6, 12));
            SetAutoProperty(user, nameof(User.Id), 7);
            SetAutoProperty(user.Customer!, nameof(Customer.UserId), 7);
            sessionGuard
                .Setup(guard => guard.EnsureCustomerAsync(
                    It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(SessionGuardResult<Customer>.Success(user.Customer!));
            userRepository
                .Setup(repository => repository.GetActiveCustomerByUserIdAsync(7, It.IsAny<CancellationToken>()))
                .ReturnsAsync(user);
            userRepository
                .Setup(repository => repository.IsPhoneNumberInUseAsync(
                    "(067)-999-88-77", 7, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            // Act
            var result = await sut.UpdateCurrentProfileAsync(
                new UpdateCustomerProfileRequest("Марія", "Петренко", "+380 67-999-88-77", new DateTime(1995, 6, 12)));

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(CustomerFailureReason.PhoneAlreadyExists, result.Error);
            userRepository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UpdateCurrentProfileAsync_WhenValid_SavesNormalizedProfileAndUpdatesCurrentUser()
        {
            // Arrange
            var (sut, userRepository, sessionGuard, store) = CreateSut();
            var user = User.CreateCustomer("Марія", "Іваненко", "(050)-123-45-67", new DateOnly(1995, 6, 12).ToDateTime(default));
            SetAutoProperty(user, nameof(User.Id), 7);
            SetAutoProperty(user.Customer!, nameof(Customer.UserId), 7);
            sessionGuard
                .Setup(guard => guard.EnsureCustomerAsync(
                    It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(SessionGuardResult<Customer>.Success(user.Customer!));
            userRepository
                .Setup(repository => repository.GetActiveCustomerByUserIdAsync(7, It.IsAny<CancellationToken>()))
                .ReturnsAsync(user);
            userRepository
                .Setup(repository => repository.IsPhoneNumberInUseAsync(
                    "(067)-999-88-77", 7, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            // Act
            var result = await sut.UpdateCurrentProfileAsync(
                new UpdateCustomerProfileRequest("  Марія  ", "  Петренко  ", "+380 67-999-88-77", new DateOnly(1995, 6, 12).ToDateTime(default)));

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Марія", user.FirstName);
            Assert.Equal("Петренко", user.LastName);
            Assert.Equal("(067)-999-88-77", user.PhoneNumber);
            Assert.Equal("Марія Петренко", store.User?.FullName);
            Assert.Equal(7, store.User?.Id);
            userRepository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        private static (
            CustomerService Sut,
            Mock<IUserRepository> UserRepository,
            Mock<ISessionGuard> SessionGuard,
            CurrentUserStore Store) CreateSut()
        {
            var userRepository = new Mock<IUserRepository>();
            var sessionGuard = new Mock<ISessionGuard>();
            var store = new CurrentUserStore();
            var sut = new CustomerService(userRepository.Object, sessionGuard.Object, store);
            return (sut, userRepository, sessionGuard, store);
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
