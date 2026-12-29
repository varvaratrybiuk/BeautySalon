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

namespace BeautySalon.ViewModels.CustomerViewModels;

public sealed record SalonLocationOption(int Id, string DisplayName);
public sealed record SalonWorkerOption(int Id, int SalonId, string FullName, string Position, List<int> ServicesId);

public partial class BookAppointmentViewModel : ObservableValidator
{
    private readonly IAppointmentService _appointmentService;
    private IReadOnlyList<SalonWorkerOption> _allWorkers = [];
    private bool _suppressMessageReset;
    private int _availabilityRequestVersion;

    public ObservableCollection<SalonLocationOption> Locations { get; } = [];
    public ObservableCollection<SalonWorkerOption> Workers { get; } = [];
    public ObservableCollection<Service> Services { get; } = [];
    public ObservableCollection<string> AvailableSlots { get; } = [];

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [NotifyPropertyChangedFor(nameof(CanSelectService))]
    [NotifyPropertyChangedFor(nameof(CanSelectWorker))]
    [NotifyPropertyChangedFor(nameof(CanSelectDate))]
    [NotifyPropertyChangedFor(nameof(CanSelectTime))]
    [Required(ErrorMessage = "Оберіть салон.")]
    private SalonLocationOption? _selectedLocation;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [NotifyPropertyChangedFor(nameof(CanSelectDate))]
    [NotifyPropertyChangedFor(nameof(CanSelectTime))]
    [Required(ErrorMessage = "Оберіть майстра.")]
    private SalonWorkerOption? _selectedWorker;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [NotifyPropertyChangedFor(nameof(CanSelectWorker))]
    [NotifyPropertyChangedFor(nameof(CanSelectDate))]
    [NotifyPropertyChangedFor(nameof(CanSelectTime))]
    [Required(ErrorMessage = "Оберіть послугу.")]
    private Service? _selectedService;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [NotifyPropertyChangedFor(nameof(CanSelectTime))]
    [Required(ErrorMessage = "Вкажіть дату.")]
    private DateTime? _appointmentDate = DateTime.Today;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Оберіть вільний час.")]
    [TimeFormat("HH:mm", ErrorMessage = "Оберіть вільний час зі списку.")]
    private string _startTime = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReady))]
    [NotifyPropertyChangedFor(nameof(CanSelectService))]
    [NotifyPropertyChangedFor(nameof(CanSelectWorker))]
    [NotifyPropertyChangedFor(nameof(CanSelectDate))]
    [NotifyPropertyChangedFor(nameof(CanSelectTime))]
    [NotifyPropertyChangedFor(nameof(IsSlotSelectionEnabled))]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _successMessage;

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

    public bool IsReady => !IsBusy;
    public bool CanSelectService => IsReady && SelectedLocation is not null;
    public bool CanSelectWorker => CanSelectService && SelectedService is not null;
    public bool CanSelectDate => CanSelectWorker && SelectedWorker is not null;
    public bool CanSelectTime => CanSelectDate && AppointmentDate is not null && !IsAvailabilityLoading && HasAvailableSlots;
    public bool IsSlotSelectionEnabled => CanSelectTime;
    public DateTime Today => DateTime.Today;
    public IAsyncRelayCommand LoadCommand { get; }

    public BookAppointmentViewModel(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
        LoadCommand = new AsyncRelayCommand(LoadOptionsAsync);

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
            nameof(IsAvailabilityLoading) or
            nameof(HasAvailableSlots) or
            nameof(CanSelectService) or
            nameof(CanSelectWorker) or
            nameof(CanSelectDate) or
            nameof(CanSelectTime) or
            nameof(IsSlotSelectionEnabled) or
            nameof(HasErrors) or
            "Item[]"))
        {
            ErrorMessage = null;
            SuccessMessage = null;
        }
    }

    partial void OnSelectedLocationChanged(SalonLocationOption? value)
    {
        ResetWorkersForSelection();
        _ = RefreshAvailabilityAsync();
    }

    partial void OnSelectedServiceChanged(Service? value)
    {
        ResetWorkersForSelection();
        _ = RefreshAvailabilityAsync();
    }

    partial void OnSelectedWorkerChanged(SalonWorkerOption? value) => _ = RefreshAvailabilityAsync();
    partial void OnAppointmentDateChanged(DateTime? value) => _ = RefreshAvailabilityAsync();

    private void ResetWorkersForSelection()
    {
        _suppressMessageReset = true;
        try
        {
            SelectedWorker = null;
            Workers.Clear();

            if (SelectedLocation is null || SelectedService is null)
                return;

            foreach (var worker in GetMatchingWorkers(SelectedLocation.Id, SelectedService.Id))
                Workers.Add(worker);
        }
        finally
        {
            _suppressMessageReset = false;
        }
    }

    private IEnumerable<SalonWorkerOption> GetMatchingWorkers(int salonId, int serviceId) =>
        _allWorkers.Where(worker => worker.SalonId == salonId && worker.ServicesId.Contains(serviceId));

    private async Task RefreshAvailabilityAsync()
    {
        var requestVersion = ++_availabilityRequestVersion;
        AvailableSlots.Clear();
        HasAvailableSlots = false;
        StartTime = string.Empty;
        WorkerWorkingHours = string.Empty;
        SalonWorkingHours = string.Empty;

        if (SelectedLocation is null || SelectedWorker is null || SelectedService is null || AppointmentDate is null)
        {
            IsAvailabilityLoading = false;
            return;
        }

        IsAvailabilityLoading = true;
        try
        {
            var result = await _appointmentService.GetCustomerBookingAvailabilityAsync(
                SelectedLocation.Id,
                SelectedWorker.Id,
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


    private async Task LoadOptionsAsync(CancellationToken cancellationToken = default)
    {
        IsBusy = true;
        ErrorMessage = null;
        SuccessMessage = null;
        SelectedWorker = null;
        SelectedService = null;
        SelectedLocation = null;
        Services.Clear();
        Locations.Clear();
        Workers.Clear();
        _allWorkers = [];

        try
        {
            var result = await _appointmentService.GetCustomerBookingOptionsAsync(cancellationToken);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error.Message;
                return;
            }

            foreach (var location in result.Value.Locations)
                Locations.Add(new SalonLocationOption(location.Id, $"{location.City}, {location.StreetName}"));

            foreach (var service in result.Value.Services)
                Services.Add(service);

            _allWorkers = [.. result.Value.Workers
                .Select(worker => new SalonWorkerOption(
                    worker.Id,
                    worker.SalonId,
                    worker.User.ToString(),
                    worker.Position,
                    [.. worker.Services.Select(s => s.Id)]))];

            _suppressMessageReset = true;
            try
            {
                SelectedLocation = Locations.FirstOrDefault();
                ClearErrors();
            }
            finally
            {
                _suppressMessageReset = false;
            }

            await RefreshAvailabilityAsync();
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося завантажити дані для запису. Перевірте підключення та спробуйте ще раз.";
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

        var location = SelectedLocation!;
        var worker = SelectedWorker!;
        var service = SelectedService!;
        var date = AppointmentDate!.Value.Date;

        if (date < DateTime.Today)
        {
            ErrorMessage = "Оберіть сьогоднішню або майбутню дату.";
            return;
        }

        var time = TimeOnly.ParseExact(StartTime, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None);
        var startDateTime = date.Add(time.ToTimeSpan());
        if (startDateTime <= DateTime.Now)
        {
            ErrorMessage = "Оберіть час у майбутньому.";
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _appointmentService.BookForCustomerAsync(
                location.Id,
                worker.Id,
                service.Id,
                startDateTime,
                cancellationToken);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error.Message;
                return;
            }

            SuccessMessage = "Запис успішно створено.";
            await RefreshAvailabilityAsync();
        }
        catch (DbUpdateException)
        {
            ErrorMessage = "Не вдалося зберегти запис. Спробуйте ще раз.";
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося перевірити доступність майстра. Перевірте підключення до бази даних.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
