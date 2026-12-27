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

    public ObservableCollection<SalonLocationOption> Locations { get; } = [];
    public ObservableCollection<SalonWorkerOption> Workers { get; } = [];
    public ObservableCollection<Service> Services { get; } = [];

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Оберіть салон.")]
    private SalonLocationOption? _selectedLocation;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Оберіть майстра.")]
    private SalonWorkerOption? _selectedWorker;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Оберіть послугу.")]
    private Service? _selectedService;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Вкажіть дату.")]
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
            nameof(HasErrors) or
            "Item[]"))
        {
            ErrorMessage = null;
            SuccessMessage = null;
        }
    }

    partial void OnSelectedLocationChanged(SalonLocationOption? value) => ResetWorkersForSelection();
    partial void OnSelectedServiceChanged(Service? value) => ResetWorkersForSelection();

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

    private async Task LoadOptionsAsync(CancellationToken cancellationToken = default)
    {
        IsBusy = true;
        ErrorMessage = null;
        SuccessMessage = null;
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
