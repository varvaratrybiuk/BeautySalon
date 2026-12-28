using BeautySalon.Navigation;
using BeautySalon.Services;
using BeautySalon.ViewModels.AuthViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalon.ViewModels
{
    public partial class BaseWindowViewModel(IAuthenticationService authenticationService, 
        INavigator<GreetingViewModel> greetingNavigator) : ObservableObject
    {
        [ObservableProperty]
        protected ObservableObject _currentPageViewModel = null!;
        private readonly IAuthenticationService _authenticationService = authenticationService;
        private readonly INavigator<GreetingViewModel> _greetingNavigator = greetingNavigator;

        [RelayCommand]
        private void Logout()
        {
            _authenticationService.Logout();
            _greetingNavigator.Navigate();
        }
    }
}
