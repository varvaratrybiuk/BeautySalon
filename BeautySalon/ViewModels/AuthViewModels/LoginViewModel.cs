using BeautySalon.Attributes;
using BeautySalon.Navigation;
using BeautySalon.Stores;
using BeautySalon.ViewModels.CustomerViewModels;
using BeautySalon.ViewModels.WorkerViewModels;
using BeautySalon.ViewModels.ManagerViewModels;
using BeautySalonDB.Enum;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BeautySalon.ViewModels.AuthViewModels
{
    public partial class LoginViewModel : ObservableValidator
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _userPasswordHasher;
        private readonly CurrentUserStore _store;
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

        public LoginViewModel(
            IUserRepository userRepository,
            IPasswordHasher<User> userPasswordHasher,
            CurrentUserStore store,
            INavigator<CustomerWindowViewModel> customerWindowNavigator,
            INavigator<WorkerWindowViewModel> workerWindowNavigator,
            INavigator<ManagerWindowViewModel> managerWindowNavigator)
        {
            _userRepository = userRepository;
            _userPasswordHasher = userPasswordHasher;
            _store = store;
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

            if (HasErrors || !ValidPhoneNumberAttribute.TryNormalizePhoneNumber(PhoneNumber, out var phoneNumber))
                return;

            var user = await _userRepository.GetActiveByPhoneNumberAsync(phoneNumber, cancellationToken);
            if (user is null
                || user.PasswordHash is null
                || _userPasswordHasher.VerifyHashedPassword(user, user.PasswordHash, Password) == PasswordVerificationResult.Failed)
            {
                ErrorMessage = "Неправильний номер телефону або пароль.";
                return;
            }

            _store.SignIn(new AuthenticatedUser(user.Id, user.ToString(), user.Role));
            if (user.Role == UserRole.Customer)
                _customerWindowNavigator.Navigate();
            else if (user.Role == UserRole.Worker)
                _workerWindowNavigator.Navigate();
            else if (user.Role == UserRole.Manager)
                _managerWindowNavigator.Navigate();
        }
    }
}
