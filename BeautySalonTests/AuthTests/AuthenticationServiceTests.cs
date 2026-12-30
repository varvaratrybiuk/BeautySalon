using BeautySalon.Errors.ErrorReasons;
using BeautySalon.Services;
using BeautySalon.Stores;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace BeautySalonTests.AuthTests
{
    public sealed class AuthenticationServiceTests
    {
        [Fact]
        public async Task RegisterCustomerAsync_WhenPhoneIsInvalid_ReturnsFailureWithoutRepositoryOrHasherCalls()
        {
            // Arrange
            var repository = new Mock<IUserRepository>();
            var passwordHasher = new Mock<IPasswordHasher<User>>();
            var sut = CreateSut(repository, passwordHasher);
            var request = new RegisterCustomerRequest(
                "Марія", "Іваненко", "123", new DateOnly(2000, 5, 15).ToDateTime(default), "Secret123!");

            // Act
            var result = await sut.RegisterCustomerAsync(request);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(AuthFailureReason.InvalidPhoneNumber, result.Error);
            repository.VerifyNoOtherCalls();
            passwordHasher.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task RegisterCustomerAsync_WhenPhoneAlreadyExists_ReturnsFailureWithoutAddingOrSaving()
        {
            // Arrange
            var repository = new Mock<IUserRepository>();
            var passwordHasher = new Mock<IPasswordHasher<User>>();
            var existingUser = User.CreateCustomer(
                "Інша", "Особа", "(050)-123-45-67", new DateOnly(1990, 1, 1).ToDateTime(default));
            repository
                .Setup(x => x.GetActiveByPhoneNumberAsync("(050)-123-45-67", It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingUser);

            var sut = CreateSut(repository, passwordHasher);
            var request = new RegisterCustomerRequest(
                "Марія", "Іваненко", "+380 50-123-45-67", new DateOnly(2000, 5, 15).ToDateTime(default), "Secret123!");

            // Act
            var result = await sut.RegisterCustomerAsync(request);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(AuthFailureReason.PhoneAlreadyExists, result.Error);
            repository.Verify(x => x.GetActiveByPhoneNumberAsync(
                "(050)-123-45-67", It.IsAny<CancellationToken>()), Times.Once);
            repository.Verify(x => x.Add(It.IsAny<User>()), Times.Never);
            repository.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            passwordHasher.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task RegisterCustomerAsync_WhenRequestIsValid_NormalizesAndSavesCustomerWithHashedPassword()
        {
            // Arrange
            var repository = new Mock<IUserRepository>();
            var passwordHasher = new Mock<IPasswordHasher<User>>();
            var savedUser = (User?)null;
            const string hashedPassword = "hashed-password";
            repository
                .Setup(x => x.GetActiveByPhoneNumberAsync("(050)-123-45-67", It.IsAny<CancellationToken>()))
                .ReturnsAsync((User?)null);
            passwordHasher
                .Setup(x => x.HashPassword(It.IsAny<User>(), "Secret123!"))
                .Returns(hashedPassword);
            repository
                .Setup(x => x.Add(It.IsAny<User>()))
                .Callback<User>(user => savedUser = user);

            var sut = CreateSut(repository, passwordHasher);
            var birthDate = new DateOnly(2000, 5, 15).ToDateTime(default);
            var request = new RegisterCustomerRequest(
                "  Марія  ", "  Іваненко  ", "+380 50-123-45-67", birthDate, "Secret123!");
            using var cancellationSource = new CancellationTokenSource();

            // Act
            var result = await sut.RegisterCustomerAsync(request, cancellationSource.Token);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(savedUser);
            Assert.Equal("Марія", savedUser.FirstName);
            Assert.Equal("Іваненко", savedUser.LastName);
            Assert.Equal("(050)-123-45-67", savedUser.PhoneNumber);
            Assert.Equal(birthDate, savedUser.BirthDate);
            Assert.Equal("hashed-password", savedUser.PasswordHash);
            Assert.NotNull(savedUser.Customer);
            repository.Verify(x => x.GetActiveByPhoneNumberAsync(
                "(050)-123-45-67", cancellationSource.Token), Times.Once);
            passwordHasher.Verify(x => x.HashPassword(savedUser, "Secret123!"), Times.Once);
            repository.Verify(x => x.Add(savedUser), Times.Once);
            repository.Verify(x => x.SaveChangesAsync(cancellationSource.Token), Times.Once);
        }

        [Fact]
        public async Task RegisterCustomerAsync_WhenRepositoryLookupIsCancelled_PropagatesCancellationWithoutSaving()
        {
            // Arrange
            var repository = new Mock<IUserRepository>();
            var passwordHasher = new Mock<IPasswordHasher<User>>();
            using var cancellationSource = new CancellationTokenSource();
            await cancellationSource.CancelAsync();
            repository
                .Setup(x => x.GetActiveByPhoneNumberAsync(
                    It.IsAny<string>(), cancellationSource.Token))
                .Returns((string _, CancellationToken token) => Task.FromCanceled<User?>(token));

            var sut = CreateSut(repository, passwordHasher);
            var request = new RegisterCustomerRequest(
                "Марія", "Іваненко", "+380 50-123-45-67", new DateOnly(2000, 5, 15).ToDateTime(default), "Secret123!");

            // Act & Assert
            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => sut.RegisterCustomerAsync(request, cancellationSource.Token));
            repository.Verify(x => x.Add(It.IsAny<User>()), Times.Never);
            repository.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            passwordHasher.VerifyNoOtherCalls();
        }

        private static AuthenticationService CreateSut(
            Mock<IUserRepository> repository,
            Mock<IPasswordHasher<User>> passwordHasher)
        {
            return new AuthenticationService(
                repository.Object,
                passwordHasher.Object,
                new CurrentUserStore());
        }
    }
}
