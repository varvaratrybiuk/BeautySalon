using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BeautySalon.ViewModels.AuthViewModels
{
    public partial class GreetingViewModel(
        LoginViewModel loginViewModel,
        RegistrationViewModel registrationViewModel) : ObservableObject
    {
        [ObservableProperty]
        private ObservableObject _currentViewModel = loginViewModel;

        [RelayCommand]
        private void ShowLogin()
        {
            CurrentViewModel = loginViewModel;
        }

        [RelayCommand]
        private void ShowRegistration()
        {
            CurrentViewModel = registrationViewModel;
        }
    }
}
