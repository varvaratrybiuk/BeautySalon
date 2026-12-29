using BeautySalon.Navigation;
using BeautySalon.Services;
using BeautySalon.Stores;
using BeautySalon.ViewModels.AuthViewModels;
using CommunityToolkit.Mvvm.Input;

namespace BeautySalon.ViewModels.CustomerViewModels;

public partial class CustomerWindowViewModel : BaseWindowUserViewModel
{
    public string CustomerName { get; private set; } = string.Empty;

    public CustomerWindowViewModel(
        CurrentUserStore currentUserStore,
        IAuthenticationService authenticationService,
        INavigator<GreetingViewModel> greetingNavigator,
        BookAppointmentViewModel bookingViewModel,
        SeeAllMyOrdersViewModel ordersViewModel,
        DeleteOrderViewModel cancellationViewModel,
        CustomerStatisticViewModel statisticsViewModel,
        ChangeInfoViewModel profileViewModel) : base(authenticationService, greetingNavigator, currentUserStore)
    {
        RefreshUser();
        BookingViewModel = bookingViewModel;
        OrdersViewModel = ordersViewModel;
        CancellationViewModel = cancellationViewModel;
        StatisticsViewModel = statisticsViewModel;
        ProfileViewModel = profileViewModel;
        CurrentPageViewModel = BookingViewModel;
    }

    private BookAppointmentViewModel BookingViewModel { get; }
    private SeeAllMyOrdersViewModel OrdersViewModel { get; }
    private DeleteOrderViewModel CancellationViewModel { get; }
    private CustomerStatisticViewModel StatisticsViewModel { get; }
    private ChangeInfoViewModel ProfileViewModel { get; }

    [RelayCommand]
    private void ShowBooking() => CurrentPageViewModel = BookingViewModel;

    [RelayCommand]
    private void ShowOrders() => CurrentPageViewModel = OrdersViewModel;

    [RelayCommand]
    private void ShowCancellation() => CurrentPageViewModel = CancellationViewModel;

    [RelayCommand]
    private void ShowStatistics() => CurrentPageViewModel = StatisticsViewModel;

    [RelayCommand]
    private void ShowProfile() => CurrentPageViewModel = ProfileViewModel;

    protected override void OnUserChanged() => RefreshUser();

    private void RefreshUser()
    {
        CustomerName = userStore.User?.FullName ?? string.Empty;
    }

}
