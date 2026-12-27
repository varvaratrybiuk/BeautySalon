using BeautySalon.Attributes;
using BeautySalon.Services;
using BeautySalonDB.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data.Common;
using System.Globalization;

namespace BeautySalon.ViewModels.ManagerViewModels;

public partial class ManagerUpdatePriceViewModel : ObservableValidator
{
    private readonly ISalonManagementService _salonManagementService;

    public ObservableCollection<Service> Services { get; } = [];
    public IAsyncRelayCommand LoadCommand { get; }

    [ObservableProperty]
    private Service? _selectedService;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Вкажіть відсоток.")]
    [PercentageRange(-100, 100, ErrorMessage = "Вкажіть відсоток від -100 до 100.")]
    private string _percentage = string.Empty;

    [ObservableProperty]
    private bool _applyToAll;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReady))]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _successMessage;

    public bool IsReady => !IsBusy;

    private bool _suppressMessageReset;

    public ManagerUpdatePriceViewModel(ISalonManagementService salonManagementService)
    {
        _salonManagementService = salonManagementService;
        LoadCommand = new AsyncRelayCommand(LoadAsync);

        ErrorsChanged += (_, _) => OnPropertyChanged("Item[]");
    }

    public string? this[string propertyName] =>
        GetErrors(propertyName).FirstOrDefault()?.ErrorMessage;

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (_suppressMessageReset)
            return;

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
        try
        {
            await RefreshServicesAsync(cancellationToken);
            ClearErrors();
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося завантажити послуги. Перевірте підключення до бази даних.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ApplyAsync(CancellationToken cancellationToken)
    {
        ErrorMessage = null;
        SuccessMessage = null;

        ValidateAllProperties();
        if (HasErrors)
            return;

        if (!ApplyToAll && SelectedService is null)
        {
            ErrorMessage = "Оберіть послугу або позначте застосування до всіх послуг.";
            return;
        }

        var percentage = decimal.Parse(Percentage, NumberStyles.Number, CultureInfo.CurrentCulture);

        IsBusy = true;
        try
        {
            var result = await _salonManagementService.UpdatePricesAsync(
                percentage,
                ApplyToAll ? null : SelectedService!.Id,
                cancellationToken);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error!.Message;
                return;
            }

            SuccessMessage = $"Ціни оновлено для {result.Value} послуг.";
            await RefreshServicesAsync(cancellationToken);
        }
        catch (ArgumentOutOfRangeException)
        {
            ErrorMessage = "Результат зміни не може бути від'ємною ціною.";
        }
        catch (DbUpdateException)
        {
            ErrorMessage = "Не вдалося зберегти оновлені ціни.";
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося оновити ціни. Перевірте підключення до бази даних.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task RefreshServicesAsync(CancellationToken cancellationToken)
    {
        var result = await _salonManagementService.GetActiveServicesAsync(cancellationToken);
        if (!result.IsSuccess)
        {
            ErrorMessage = result.Error!.Message;
            return;
        }

        var services = result.Value;
        _suppressMessageReset = true;
        try
        {
            Services.Clear();
            foreach (var service in services)
                Services.Add(service);
            if (SelectedService is not null)
                SelectedService = Services.FirstOrDefault(service => service.Id == SelectedService.Id);
            SelectedService ??= Services.FirstOrDefault();
        }
        finally
        {
            _suppressMessageReset = false;
        }
    }
}
