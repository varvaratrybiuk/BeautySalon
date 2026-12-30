using BeautySalon.Attributes;
using BeautySalon.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data.Common;

namespace BeautySalon.ViewModels.CustomerViewModels;

public partial class ChangeInfoViewModel : ObservableValidator
{
    private readonly ICustomerService _customerService;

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
    [BirthDate]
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

    public ChangeInfoViewModel(ICustomerService customerService)
    {
        _customerService = customerService;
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
            var profile = await _customerService.GetCurrentProfileAsync(cancellationToken);
            if (!profile.IsSuccess)
            {
                ErrorMessage = profile.Error!.Message;
                return;
            }

            var user = profile.Value;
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

        if (!ValidPhoneNumberAttribute.TryNormalizePhoneNumber(PhoneNumber, out var normalizedPhoneNumber))
        {
            ErrorMessage = "Введіть коректний номер телефону.";
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _customerService.UpdateCurrentProfileAsync(
                new UpdateCustomerProfileRequest(FirstName, LastName, normalizedPhoneNumber, BirthDate.Value),
                cancellationToken);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error!.Message;
                return;
            }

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

