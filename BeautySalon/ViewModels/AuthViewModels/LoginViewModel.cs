using BeautySalon.Attributes;
using BeautySalon.Navigation;
using BeautySalon.Stores;
using BeautySalon.ViewModels.CustomerViewModels;
using BeautySalon.ViewModels.WorkerViewModels;
using BeautySalon.ViewModels.ManagerViewModels;
using BeautySalonDB.Enum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using BeautySalon.Services;

namespace BeautySalon.ViewModels.AuthViewModels
{
    public partial class LoginViewModel : ObservableValidator
    {
        private readonly INavigator<CustomerWindowViewModel> _customerWindowNavigator;
        private readonly INavigator<WorkerWindowViewModel> _workerWindowNavigator;
        private readonly INavigator<ManagerWindowViewModel> _managerWindowNavigator;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Вкажіть номер телефону.")]
        [ValidPhoneNumber]
        private string _phoneNumber = string.Empty;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Вкажіть пароль.")]
        private string _password = string.Empty;

        [ObservableProperty]
        private bool _showPassword;

        [ObservableProperty]
        private string? _errorMessage;

        private readonly IAuthenticationService _authenticationService;

        public LoginViewModel(
            IAuthenticationService authenticationService,
            INavigator<CustomerWindowViewModel> customerWindowNavigator,
            INavigator<WorkerWindowViewModel> workerWindowNavigator,
            INavigator<ManagerWindowViewModel> managerWindowNavigator)
        {
            _authenticationService = authenticationService;
            _customerWindowNavigator = customerWindowNavigator;
            _workerWindowNavigator = workerWindowNavigator;
            _managerWindowNavigator = managerWindowNavigator;

            ErrorsChanged += (_, _) => OnPropertyChanged("Item[]");
        }

        public string? this[string propertyName] =>
            GetErrors(propertyName).FirstOrDefault()?.ErrorMessage;

        protected override void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);

            if (ErrorMessage is not null && e.PropertyName is not (nameof(ErrorMessage) or nameof(HasErrors) or "Item[]"))
                ErrorMessage = null;
        }

        [RelayCommand]
        private async Task LoginAsync(CancellationToken cancellationToken)
        {
            ErrorMessage = null;
            ValidateAllProperties();

            if (HasErrors)
                return;

            var result = await _authenticationService.LoginAsync(PhoneNumber, Password, cancellationToken);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error.Message;
                return;
            }

            var user = result.Value;

            switch (user.Role)
            {
                case UserRole.Customer:
                    _customerWindowNavigator.Navigate();
                    break;
                case UserRole.Worker:
                    _workerWindowNavigator.Navigate();
                    break;
                case UserRole.Manager:
                    _managerWindowNavigator.Navigate();
                    break;
            }

        }
    }
}
