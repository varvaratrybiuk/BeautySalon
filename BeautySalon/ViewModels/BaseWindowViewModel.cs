using BeautySalon.Navigation;
using BeautySalon.Services;
using BeautySalon.Stores;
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

    public abstract partial class BaseWindowUserViewModel : BaseWindowViewModel, IDisposable
    {
        protected readonly CurrentUserStore userStore;

        protected BaseWindowUserViewModel(IAuthenticationService authenticationService,
            INavigator<GreetingViewModel> greetingNavigator, CurrentUserStore currentUserStore) : base(authenticationService, greetingNavigator)
        {
            userStore = currentUserStore;
            userStore.Changed += OnUserChanged;
        }

        protected abstract void OnUserChanged();

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
                userStore.Changed -= OnUserChanged;
        }
    }
}
