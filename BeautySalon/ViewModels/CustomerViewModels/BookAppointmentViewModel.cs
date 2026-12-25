using BeautySalon.Guards;
using BeautySalon.Stores;
using BeautySalonDB.Enum;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Data.Common;
using System.Globalization;

namespace BeautySalon.ViewModels.CustomerViewModels;

public sealed record SalonLocationOption(int Id, string DisplayName);
public sealed record SalonWorkerOption(int Id, int SalonId, string FullName, string Position, List<int> ServicesId);

public partial class BookAppointmentViewModel : ObservableObject
{
    private readonly ISalonLocationRepository _locationRepository;
    private readonly ISalonWorkerRepository _workerRepository;
    private readonly IServiceRepository _serviceRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly ISessionGuard _sessionGuard;
    private IReadOnlyList<SalonWorkerOption> _allWorkers = [];

    private int? _customerId;

    public ObservableCollection<SalonLocationOption> Locations { get; } = [];
    public ObservableCollection<SalonWorkerOption> Workers { get; } = [];
    public ObservableCollection<Service> Services { get; } = [];

    [ObservableProperty]
    private SalonLocationOption? _selectedLocation;

    [ObservableProperty]
    private SalonWorkerOption? _selectedWorker;

    [ObservableProperty]
    private Service? _selectedService;

    [ObservableProperty]
    private DateTime? _appointmentDate = DateTime.Today;

    [ObservableProperty]
    private string _startTime = "09:00";

    [ObservableProperty]
    private bool _isBusy;

    public bool IsReady => !IsBusy;
    public string LoadingMessage => IsBusy ? "Завантаження..." : string.Empty;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _successMessage;

    public DateTime Today => DateTime.Today;
    public IAsyncRelayCommand LoadCommand { get; }

    public BookAppointmentViewModel(
        ISalonLocationRepository locationRepository,
        ISalonWorkerRepository workerRepository,
        IServiceRepository serviceRepository,
        IAppointmentRepository appointmentRepository,
        ISessionGuard sessionGuard)
    {
        _locationRepository = locationRepository;
        _workerRepository = workerRepository;
        _serviceRepository = serviceRepository;
        _appointmentRepository = appointmentRepository;
        _sessionGuard = sessionGuard;
        LoadCommand = new AsyncRelayCommand(LoadOptionsAsync);
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(IsReady));
        OnPropertyChanged(nameof(LoadingMessage));
    }

    partial void OnAppointmentDateChanged(DateTime? value)
    {
        ErrorMessage = null;
        SuccessMessage = null;
    }

    partial void OnSelectedLocationChanged(SalonLocationOption? value)
    {
        SelectedWorker = null;
        RefreshWorkers();
    }

    partial void OnSelectedServiceChanged(Service? value)
    {
        SelectedWorker = null;
        RefreshWorkers();
    }

    private void RefreshWorkers()
    {
        Workers.Clear();

        if (SelectedLocation is null || SelectedService is null)
            return;

        foreach (var worker in _allWorkers.Where(worker =>
                     worker.SalonId == SelectedLocation.Id &&
                     worker.ServicesId.Contains(SelectedService.Id)))
        {
            Workers.Add(worker);
        }
    }

    partial void OnStartTimeChanged(string value)
    {
        ErrorMessage = null;
        SuccessMessage = null;
    }

    async Task LoadOptionsAsync(CancellationToken cancellationToken = default)
    {
        IsBusy = true;
        ErrorMessage = null;
        Services.Clear();
        Locations.Clear();
        _allWorkers = [];
        try
        {
            var session = await _sessionGuard.EnsureCustomerAsync(cancellationToken: cancellationToken);

            if (!session.IsSuccess)
            {
                ErrorMessage = session.ErrorMessage;
                return;
            }

            var customer = session.Profile!;
            _customerId = customer.Id;

            var locations = await _locationRepository.GetActiveAsync(cancellationToken);
            var services = await _serviceRepository.GetActiveAsync(cancellationToken);
            var workers = await _workerRepository.GetActiveAsync(cancellationToken);

            foreach (var location in locations)
                Locations.Add(new SalonLocationOption(location.Id, $"{location.City}, {location.StreetName}"));
            foreach (var service in services)
                Services.Add(service);

            _allWorkers = [.. workers.Select(worker => new SalonWorkerOption(worker.Id, worker.SalonId, worker.User.ToString(), worker.Position, [.. worker.Services.Select(s => s.Id)]))];

            SelectedLocation = Locations.FirstOrDefault();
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

        if (_customerId is null)
        {
            ErrorMessage = "Не вдалося визначити профіль клієнта. Перезайдіть у застосунок.";
            return;
        }

        if (SelectedLocation is null || SelectedWorker is null || SelectedService is null || AppointmentDate is null)
        {
            ErrorMessage = "Оберіть салон, майстра, послугу та дату.";
            return;
        }


        if (SelectedWorker.SalonId != SelectedLocation.Id)
        {
            ErrorMessage = "Обраний майстер не працює у вибраному салоні.";
            return;
        }

        if (!SelectedWorker.ServicesId.Contains(SelectedService.Id))
        {
            ErrorMessage = "Обраний майстер не надає цю послугу.";
            return;
        }

        if (!TimeOnly.TryParseExact(StartTime, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time))
        {
            ErrorMessage = "Вкажіть час у форматі HH:mm, наприклад 09:30.";
            return;
        }

        var startDateTime = AppointmentDate.Value.Date.Add(time.ToTimeSpan());
        if (startDateTime <= DateTime.Now)
        {
            ErrorMessage = "Оберіть час у майбутньому.";
            return;
        }

        var endDateTime = startDateTime.Add(SelectedService.Duration.ToTimeSpan());
        IsBusy = true;
        try
        {
            if (await _appointmentRepository.IsWorkerBusyAsync(
                    SelectedWorker.Id,
                    startDateTime,
                    endDateTime,
                    cancellationToken))
            {
                ErrorMessage = "Цей час зайнятий. Оберіть інший час.";
                return;
            }

            var appointment = Appointment.CreateBooked(
                _customerId.Value,
                startDateTime,
                SelectedService.Id,
                SelectedWorker.Id,
                SelectedService.Price);
            _appointmentRepository.Add(appointment);
            await _appointmentRepository.SaveChangesAsync(cancellationToken);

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
