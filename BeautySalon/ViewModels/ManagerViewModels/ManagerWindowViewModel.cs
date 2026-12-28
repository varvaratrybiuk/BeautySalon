using BeautySalon.Navigation;
using BeautySalon.Services;
using BeautySalon.ViewModels.AuthViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BeautySalon.ViewModels.ManagerViewModels;

public partial class ManagerWindowViewModel : BaseWindowViewModel
{
    public ManagerWindowViewModel(
        IAuthenticationService authenticationService,
        INavigator<GreetingViewModel> greetingNavigator,
        ManagerAddWorkerViewModel addWorkerViewModel,
        ManagerStatisticsViewModel statisticsViewModel,
        ManagerUpdateWorkerViewModel updateWorkerViewModel,
        ManagerDeleteWorkerViewModel deleteWorkerViewModel,
        ManagerUpdatePriceViewModel updatePriceViewModel) : base(authenticationService, greetingNavigator)
    {
        AddWorkerViewModel = addWorkerViewModel;
        StatisticsViewModel = statisticsViewModel;
        UpdateWorkerViewModel = updateWorkerViewModel;
        DeleteWorkerViewModel = deleteWorkerViewModel;
        UpdatePriceViewModel = updatePriceViewModel;
        CurrentPageViewModel = AddWorkerViewModel;
    }

    private ManagerAddWorkerViewModel AddWorkerViewModel { get; }
    private ManagerStatisticsViewModel StatisticsViewModel { get; }
    private ManagerUpdateWorkerViewModel UpdateWorkerViewModel { get; }
    private ManagerDeleteWorkerViewModel DeleteWorkerViewModel { get; }
    private ManagerUpdatePriceViewModel UpdatePriceViewModel { get; }

    [RelayCommand]
    private void ShowAddWorker() => CurrentPageViewModel = AddWorkerViewModel;

    [RelayCommand]
    private void ShowStatistics() => CurrentPageViewModel = StatisticsViewModel;

    [RelayCommand]
    private void ShowUpdateWorker() => CurrentPageViewModel = UpdateWorkerViewModel;

    [RelayCommand]
    private void ShowDeleteWorker() => CurrentPageViewModel = DeleteWorkerViewModel;

    [RelayCommand]
    private void ShowUpdatePrice() => CurrentPageViewModel = UpdatePriceViewModel;


}
