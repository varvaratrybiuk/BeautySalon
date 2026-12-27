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

namespace BeautySalon.ViewModels.WorkerViewModels;

public partial class WorkerAddAppointmentViewModel : ObservableValidator
{
    private readonly IAppointmentService _appointmentService;

    public ObservableCollection<Service> Services { get; } = [];
    public IAsyncRelayCommand LoadCommand { get; }

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Оберіть послугу.")]
    private Service? _selectedService;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Вкажіть телефон клієнта.")]
    [ValidPhoneNumber]
    private string _customerPhoneNumber = string.Empty;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Оберіть дату.")]
    private DateTime? _appointmentDate = DateTime.Today;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Вкажіть час.")]
    [TimeFormat("HH:mm", ErrorMessage = "Вкажіть час у форматі HH:mm, наприклад 09:30.")]
    private string _startTime = "09:00";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReady))]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _successMessage;

    public bool IsReady => !IsBusy;
    public DateTime Today => DateTime.Today;

    private bool _suppressMessageReset;

    public WorkerAddAppointmentViewModel(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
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
        Services.Clear();
        try
        {
            var result = await _appointmentService.GetWorkerServicesAsync(cancellationToken);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error!.Message;
                return;
            }

            foreach (var service in result.Value)
                Services.Add(service);

            _suppressMessageReset = true;
            try
            {
                SelectedService = Services.FirstOrDefault();
                ClearErrors();
            }
            finally
            {
                _suppressMessageReset = false;
            }
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося завантажити послуги працівника. Перевірте підключення та спробуйте ще раз.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SubmitAsync(CancellationToken cancellationToken)
    {
        ErrorMessage = null;
        SuccessMessage = null;

        if (IsBusy)
            return;

        ValidateAllProperties();
        if (HasErrors)
            return;

        if (AppointmentDate!.Value.Date < DateTime.Today)
        {
            ErrorMessage = "Оберіть сьогоднішню або майбутню дату.";
            return;
        }

        var time = TimeOnly.ParseExact(StartTime, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None);
        var startTime = AppointmentDate.Value.Date.Add(time.ToTimeSpan());
        if (startTime <= DateTime.Now)
        {
            ErrorMessage = "Оберіть час у майбутньому.";
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _appointmentService.BookForWorkerAsync(
                CustomerPhoneNumber,
                SelectedService!.Id,
                startTime,
                cancellationToken);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error!.Message;
                return;
            }

            _suppressMessageReset = true;
            try
            {
                CustomerPhoneNumber = string.Empty;
                ClearErrors(nameof(CustomerPhoneNumber));
                SuccessMessage = "Запис успішно створено.";
            }
            finally
            {
                _suppressMessageReset = false;
            }
        }
        catch (DbUpdateException)
        {
            ErrorMessage = "Не вдалося зберегти запис. Перевірте дані та спробуйте ще раз.";
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося створити запис. Перевірте підключення до бази даних.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
