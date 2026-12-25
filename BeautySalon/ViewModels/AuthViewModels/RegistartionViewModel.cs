using BeautySalon.Attributes;
using BeautySalon.Navigation;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace BeautySalon.ViewModels.AuthViewModels
{
    using BeautySalonDB.Repositories;
    using System.ComponentModel;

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

        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _userPasswordHasher;
        private readonly INavigator<LoginViewModel> _navigator;

        public RegistrationViewModel(
            IUserRepository userRepository,
            IPasswordHasher<User> userPasswordHasher,
            INavigator<LoginViewModel> navigator)
        {
            _userRepository = userRepository;
            _userPasswordHasher = userPasswordHasher;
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

            if (HasErrors || !ValidPhoneNumberAttribute.TryNormalizePhoneNumber(PhoneNumber, out var phoneNumber))
                return;

            if (!BirthDate.HasValue)
                return;

            var existingUser = await _userRepository.GetActiveByPhoneNumberAsync(phoneNumber, cancellationToken);
            if (existingUser is not null)
            {
                ErrorMessage = "Обліковий запис із цим номером телефону вже існує.";
                return;
            }

            var user = User.CreateCustomer(
                FirstName.Trim(),
                LastName.Trim(),
                phoneNumber,
                BirthDate.Value);

            user.SetPasswordHash(_userPasswordHasher.HashPassword(user, Password));

            try
            {
                _userRepository.Add(user);
                await _userRepository.SaveChangesAsync(cancellationToken);
                _navigator.Navigate();
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                ErrorMessage = "Не вдалося створити обліковий запис. Перевірте дані та спробуйте ще раз.";
            }
        }
    }
}
