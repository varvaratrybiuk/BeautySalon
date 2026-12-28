using BeautySalon.Stores;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BeautySalon.ViewModels.CustomerViewModels;

public partial class CustomerWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableObject _currentPageViewModel = null!;

    public string CustomerName { get; }

    public CustomerWindowViewModel(
        CurrentUserStore currentUserStore,
        BookAppointmentViewModel bookingViewModel,
        SeeAllMyOrdersViewModel ordersViewModel,
        DeleteOrderViewModel cancellationViewModel,
        CustomerStatisticViewModel statisticsViewModel,
        ChangeInfoViewModel profileViewModel)
    {
        CustomerName = currentUserStore.User?.FullName ?? string.Empty;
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
}
