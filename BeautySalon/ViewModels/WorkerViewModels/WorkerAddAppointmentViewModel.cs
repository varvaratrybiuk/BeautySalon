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
    private bool _suppressMessageReset;
    private int _availabilityRequestVersion;

    public ObservableCollection<Service> Services { get; } = [];
    public ObservableCollection<string> AvailableSlots { get; } = [];
    public IAsyncRelayCommand LoadCommand { get; }

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [NotifyPropertyChangedFor(nameof(CanSelectDate))]
    [NotifyPropertyChangedFor(nameof(CanSelectTime))]
    [NotifyPropertyChangedFor(nameof(IsSlotSelectionEnabled))]
    [Required(ErrorMessage = "Оберіть послугу.")]
    private Service? _selectedService;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Вкажіть телефон клієнта.")]
    [ValidPhoneNumber]
    private string _customerPhoneNumber = string.Empty;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [NotifyPropertyChangedFor(nameof(CanSelectTime))]
    [NotifyPropertyChangedFor(nameof(IsSlotSelectionEnabled))]
    [Required(ErrorMessage = "Оберіть дату.")]
    private DateTime? _appointmentDate = DateTime.Today;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Оберіть вільний час.")]
    [TimeFormat("HH:mm", ErrorMessage = "Оберіть вільний час зі списку.")]
    private string _startTime = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReady))]
    [NotifyPropertyChangedFor(nameof(CanSelectDate))]
    [NotifyPropertyChangedFor(nameof(CanSelectTime))]
    [NotifyPropertyChangedFor(nameof(IsSlotSelectionEnabled))]
    private bool _isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSelectTime))]
    [NotifyPropertyChangedFor(nameof(IsSlotSelectionEnabled))]
    private bool _isAvailabilityLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSelectTime))]
    [NotifyPropertyChangedFor(nameof(IsSlotSelectionEnabled))]
    private bool _hasAvailableSlots;

    [ObservableProperty]
    private string _workerWorkingHours = string.Empty;

    [ObservableProperty]
    private string _salonWorkingHours = string.Empty;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _successMessage;

    public bool IsReady => !IsBusy;
    public bool CanSelectDate => IsReady && SelectedService is not null;
    public bool CanSelectTime => CanSelectDate && AppointmentDate is not null && !IsAvailabilityLoading && HasAvailableSlots;
    public bool IsSlotSelectionEnabled => CanSelectTime;
    public DateTime Today => DateTime.Today;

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
            nameof(CanSelectDate) or
            nameof(CanSelectTime) or
            nameof(IsSlotSelectionEnabled) or
            nameof(IsAvailabilityLoading) or
            nameof(HasAvailableSlots) or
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

    partial void OnSelectedServiceChanged(Service? value) => _ = RefreshAvailabilityAsync();
    partial void OnAppointmentDateChanged(DateTime? value) => _ = RefreshAvailabilityAsync();

    private async Task RefreshAvailabilityAsync()
    {
        var requestVersion = ++_availabilityRequestVersion;
        AvailableSlots.Clear();
        HasAvailableSlots = false;
        StartTime = string.Empty;
        WorkerWorkingHours = string.Empty;
        SalonWorkingHours = string.Empty;

        if (SelectedService is null || AppointmentDate is null)
        {
            IsAvailabilityLoading = false;
            return;
        }

        IsAvailabilityLoading = true;
        try
        {
            var result = await _appointmentService.GetWorkerBookingAvailabilityAsync(
                SelectedService.Id,
                AppointmentDate.Value,
                CancellationToken.None);

            if (requestVersion != _availabilityRequestVersion)
                return;

            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error.Message;
                return;
            }

            WorkerWorkingHours = result.Value.WorkerWorkingHours;
            SalonWorkingHours = result.Value.SalonWorkingHours;

            foreach (var slot in result.Value.AvailableStartTimes)
                AvailableSlots.Add(slot);

            HasAvailableSlots = AvailableSlots.Count > 0;
            StartTime = AvailableSlots.FirstOrDefault() ?? string.Empty;
        }
        catch (DbException)
        {
            if (requestVersion == _availabilityRequestVersion)
                ErrorMessage = "Не вдалося перевірити вільний час. Перевірте підключення та спробуйте ще раз.";
        }
        finally
        {
            if (requestVersion == _availabilityRequestVersion)
                IsAvailabilityLoading = false;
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
                ErrorMessage = result.Error.Message;
                return;
            }

            _suppressMessageReset = true;
            try
            {
                CustomerPhoneNumber = string.Empty;
                ClearErrors(nameof(CustomerPhoneNumber));
                SuccessMessage = "Запис успішно створено.";
                await RefreshAvailabilityAsync();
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
