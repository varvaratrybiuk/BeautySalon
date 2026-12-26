using BeautySalon.Attributes;
using BeautySalon.Guards;
using BeautySalon.Stores;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data.Common;

namespace BeautySalon.ViewModels.CustomerViewModels;

public partial class ChangeInfoViewModel : ObservableValidator
{
    private readonly IUserRepository _userRepository;
    private readonly ISessionGuard _sessionGuard;
    private readonly CurrentUserStore _currentUserStore;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Вкажіть ім'я.")]
    [StringLength(25, ErrorMessage = "Ім'я має містити не більше 25 символів.")]
    private string _firstName = string.Empty;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Вкажіть прізвище.")]
    [StringLength(50, ErrorMessage = "Прізвище має містити не більше 50 символів.")]
    private string _lastName = string.Empty;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Вкажіть номер телефону.")]
    [ValidPhoneNumber]
    private string _phoneNumber = string.Empty;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Вкажіть дату народження.")]
    private DateTime? _birthDate;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReady))]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _successMessage;

    public bool IsReady => !IsBusy;
    public IAsyncRelayCommand LoadCommand { get; }

    public ChangeInfoViewModel(
        IUserRepository userRepository,
        ISessionGuard sessionGuard,
        CurrentUserStore currentUserStore)
    {
        _userRepository = userRepository;
        _sessionGuard = sessionGuard;
        _currentUserStore = currentUserStore;
        LoadCommand = new AsyncRelayCommand(LoadAsync);

        ErrorsChanged += (_, _) => OnPropertyChanged("Item[]");
    }

    public string? this[string propertyName] =>
        GetErrors(propertyName).FirstOrDefault()?.ErrorMessage;

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.PropertyName is not (
            nameof(ErrorMessage) or
            nameof(SuccessMessage) or
            nameof(IsBusy) or
            nameof(IsReady) or
            nameof(HasErrors) or
            "Item[]"))
        {
            ErrorMessage = null;
            SuccessMessage = null;
        }
    }

    private async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        IsBusy = true;
        ErrorMessage = null;
        SuccessMessage = null;

        try
        {
            var session = await _sessionGuard.EnsureCustomerAsync(cancellationToken: cancellationToken);
            if (!session.IsSuccess)
            {
                ErrorMessage = session.ErrorMessage;
                return;
            }

            var user = await _userRepository.GetActiveCustomerByUserIdAsync(
                session.Profile!.UserId,
                cancellationToken);
            if (user is null)
            {
                ErrorMessage = "Не вдалося завантажити дані профілю клієнта.";
                return;
            }

            FirstName = user.FirstName;
            LastName = user.LastName;
            PhoneNumber = user.PhoneNumber;
            BirthDate = user.BirthDate;

            ClearErrors();
            ErrorMessage = null;
            SuccessMessage = null;
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося завантажити дані профілю. Перевірте підключення та спробуйте ще раз.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        ErrorMessage = null;
        SuccessMessage = null;
        ValidateAllProperties();

        if (HasErrors)
            return;

        if (BirthDate!.Value.Date > DateTime.Today)
        {
            ErrorMessage = "Дата народження не може бути в майбутньому.";
            return;
        }

        if (!ValidPhoneNumberAttribute.TryNormalizePhoneNumber(PhoneNumber, out var normalizedPhoneNumber))
        {
            ErrorMessage = "Введіть коректний номер телефону.";
            return;
        }

        IsBusy = true;
        try
        {
            var session = await _sessionGuard.EnsureCustomerAsync(cancellationToken: cancellationToken);
            if (!session.IsSuccess)
            {
                ErrorMessage = session.ErrorMessage;
                return;
            }

            var user = await _userRepository.GetActiveCustomerByUserIdAsync(
                session.Profile!.UserId,
                cancellationToken);
            if (user is null)
            {
                ErrorMessage = "Не вдалося знайти активний профіль клієнта.";
                return;
            }

            var existingUser = await _userRepository.GetActiveByPhoneNumberAsync(
                normalizedPhoneNumber,
                cancellationToken);
            if (existingUser is not null && existingUser.Id != user.Id)
            {
                ErrorMessage = "Обліковий запис із цим номером телефону вже існує.";
                return;
            }

            user.UpdateProfile(FirstName.Trim(), LastName.Trim(), normalizedPhoneNumber, BirthDate.Value);
            await _userRepository.SaveChangesAsync(cancellationToken);

            _currentUserStore.SignIn(new AuthenticatedUser(user.Id, user.ToString(), user.Role));
            SuccessMessage = "Дані профілю успішно оновлено.";
        }
        catch (DbUpdateException)
        {
            ErrorMessage = "Не вдалося зберегти зміни профілю. Перевірте дані та спробуйте ще раз.";
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося оновити профіль. Перевірте підключення до бази даних.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}

