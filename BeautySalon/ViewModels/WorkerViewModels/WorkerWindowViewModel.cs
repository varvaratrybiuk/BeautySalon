using BeautySalon.Navigation;
using BeautySalon.Services;
using BeautySalon.Stores;
using BeautySalon.ViewModels.AuthViewModels;
using CommunityToolkit.Mvvm.Input;

namespace BeautySalon.ViewModels.WorkerViewModels;

public partial class WorkerWindowViewModel : BaseWindowUserViewModel
{
    public string WorkerName { get; private set; } = string.Empty;

    public WorkerWindowViewModel(
        CurrentUserStore currentUserStore,
        IAuthenticationService authenticationService,
        INavigator<GreetingViewModel> greetingNavigator,
        WorkerScheduleViewModel scheduleViewModel,
        WorkerAddAppointmentViewModel addAppointmentViewModel,
        WorkerStatisticViewModel statisticViewModel) : base(authenticationService, greetingNavigator, currentUserStore)
    {
        RefreshUser();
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

    protected override void OnUserChanged() => RefreshUser();

    private void RefreshUser()
    {
        WorkerName = userStore.User?.FullName ?? string.Empty;
    }



}
