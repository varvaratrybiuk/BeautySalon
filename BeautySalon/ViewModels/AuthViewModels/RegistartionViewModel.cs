using BeautySalon.Attributes;
using BeautySalon.Navigation;
using BeautySalon.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BeautySalon.ViewModels.AuthViewModels
{

    public partial class RegistrationViewModel : ObservableValidator
    {
        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Вкажіть ім'я.")]
        private string _firstName = string.Empty;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Вкажіть прізвище.")]
        private string _lastName = string.Empty;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Вкажіть номер телефону.")]
        [ValidPhoneNumber]
        private string _phoneNumber = "+380 ";

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Вкажіть дату народження.")]
        [BirthDate]
        private DateTime? _birthDate;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Вкажіть пароль.")]
        [StrongPassword]
        private string _password = string.Empty;

        [ObservableProperty]
        private bool _showPassword;

        [ObservableProperty]
        private string? _errorMessage;

        private readonly IAuthenticationService _authenticationService;
        private readonly INavigator<LoginViewModel> _navigator;

        public RegistrationViewModel(
            IAuthenticationService authenticationService,
            INavigator<LoginViewModel> navigator)
        {

            _authenticationService = authenticationService;
            _navigator = navigator;

            ErrorsChanged += (_, _) => OnPropertyChanged("Item[]");
        }

        public string? this[string propertyName] => GetErrors(propertyName).FirstOrDefault()?.ErrorMessage;

        protected override void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);

            if (ErrorMessage is not null && e.PropertyName is not (nameof(ErrorMessage) or nameof(HasErrors)))
                ErrorMessage = null;
        }

        [RelayCommand]
        public async Task Register(CancellationToken cancellationToken = default)
        {
            ErrorMessage = null;
            ValidateAllProperties();

            if (HasErrors)
                return;

            var request = new RegisterCustomerRequest(
                FirstName.Trim(),
                LastName.Trim(),
                PhoneNumber,
                BirthDate!.Value,
                Password);
            try
            {
                var result = await _authenticationService.RegisterCustomerAsync(request, cancellationToken);
                if (!result.IsSuccess)
                {

                    ErrorMessage = result.Error.Message;
                    return;
                }
                _navigator.Navigate();
            }
            catch (DbUpdateException)
            {
                ErrorMessage = "Не вдалося зареєструвати користувача. Cпробуйте ще раз.";
                return;
            }
        }
    }
}
