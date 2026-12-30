using BeautySalon.Errors;
using BeautySalon.Errors.ErrorReasons;
using BeautySalon.Services;
using BeautySalon.ViewModels.ManagerViewModels;
using BeautySalonDB.Models;
using Moq;
using System.Reflection;

namespace BeautySalonTests.ManagerTests
{
    public sealed class ManagerStatisticsViewModelTests
    {
        [Fact]
        public async Task LoadCommand_WhenServiceReturnsFailure_SetsErrorAndResetsBusy()
        {
            // Arrange
            var salonService = new Mock<ISalonManagementService>();
            salonService
                .Setup(service => service.GetStatisticsDataAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<ManagerStatisticsData>.Failure(SalonFailureReason.ManagerRequired));
            var sut = new ManagerStatisticsViewModel(salonService.Object);

            // Act
            await sut.LoadCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(SalonFailureReason.ManagerRequired.Message, sut.ErrorMessage);
            Assert.Empty(sut.Options);
            Assert.Empty(sut.Rows);
            Assert.False(sut.IsBusy);
        }

        [Fact]
        public async Task LoadCommand_WhenStatisticsLoad_PopulatesOptionsForSelectedCategory()
        {
            // Arrange
            var location = CreateLocation(1, "Київ", "Хрещатик 1");
            var customerUser = User.CreateCustomer(
                "Марія", "Іваненко", "(050)-123-45-67", new DateOnly(1995, 6, 12).ToDateTime(default));
            SetAutoProperty(customerUser.Customer!, nameof(Customer.Id), 7);
            var salonService = new Mock<ISalonManagementService>();
            salonService
                .Setup(service => service.GetStatisticsDataAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<ManagerStatisticsData>.Success(
                    new ManagerStatisticsData(
                        [],
                        [location],
                        [customerUser.Customer!])));
            var sut = new ManagerStatisticsViewModel(salonService.Object);

            // Act
            await sut.LoadCommand.ExecuteAsync(null);

            // Assert default category: salons
            var salonOption = Assert.Single(sut.Options);
            Assert.Equal(1, salonOption.Id);
            Assert.Equal("Київ, Хрещатик 1", salonOption.Name);

            // Act
            sut.SelectedCategory = ManagerStatisticsCategory.Customer;

            // Assert
            var customerOption = Assert.Single(sut.Options);
            Assert.Equal(7, customerOption.Id);
            Assert.Equal("Марія Іваненко", customerOption.Name);
            Assert.Empty(sut.Rows);
            Assert.Equal(0m, sut.AveragePrice);
        }

        private static SalonLocation CreateLocation(int id, string city, string streetName)
        {
            var location = (SalonLocation)Activator.CreateInstance(typeof(SalonLocation), nonPublic: true)!;
            SetAutoProperty(location, nameof(SalonLocation.Id), id);
            SetAutoProperty(location, nameof(SalonLocation.City), city);
            SetAutoProperty(location, nameof(SalonLocation.StreetName), streetName);
            return location;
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
