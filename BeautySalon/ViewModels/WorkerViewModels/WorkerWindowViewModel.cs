using BeautySalon.Navigation;
using BeautySalon.Services;
using BeautySalon.Stores;
using BeautySalon.ViewModels.AuthViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BeautySalon.ViewModels.WorkerViewModels;

public partial class WorkerWindowViewModel : BaseWindowViewModel
{

    public string WorkerName { get; }
    
    public WorkerWindowViewModel(
        CurrentUserStore currentUserStore,
        IAuthenticationService authenticationService,
        INavigator<GreetingViewModel> greetingNavigator,
        WorkerScheduleViewModel scheduleViewModel,
        WorkerAddAppointmentViewModel addAppointmentViewModel,
        WorkerStatisticViewModel statisticViewModel) : base(authenticationService, greetingNavigator)
    {
        WorkerName = currentUserStore.User?.FullName ?? string.Empty;
        ScheduleViewModel = scheduleViewModel;
        AddAppointmentViewModel = addAppointmentViewModel;
        StatisticViewModel = statisticViewModel;
        CurrentPageViewModel = ScheduleViewModel;
    }

    private WorkerScheduleViewModel ScheduleViewModel { get; }
    private WorkerAddAppointmentViewModel AddAppointmentViewModel { get; }
    private WorkerStatisticViewModel StatisticViewModel { get; }

    [RelayCommand]
    private void ShowSchedule() => CurrentPageViewModel = ScheduleViewModel;

    [RelayCommand]
    private void ShowAddAppointment() => CurrentPageViewModel = AddAppointmentViewModel;

    [RelayCommand]
    private void ShowStatistics() => CurrentPageViewModel = StatisticViewModel;

}
