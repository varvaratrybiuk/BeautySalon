using BeautySalon.Guards;
using BeautySalon.Services;
using BeautySalonDB.Enum;
using BeautySalonDB.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Data.Common;

namespace BeautySalon.ViewModels.WorkerViewModels;

public partial class WorkerStatisticViewModel : ObservableObject
{
    private readonly IAppointmentService _appointmentService;
    private readonly ISessionGuard _sessionGuard;
    private int? _workerId;
    private IReadOnlyList<Appointment> _appointments = [];

    public ObservableCollection<Service> Services { get; } = [];
    public ObservableCollection<WorkerStatisticRow> Statistics { get; } = [];
    public IAsyncRelayCommand LoadCommand { get; }

    [ObservableProperty]
    private Service? _selectedService;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReady))]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private decimal _totalPrice;

    [ObservableProperty]
    private int _appointmentCount;
    public bool IsReady => !IsBusy;

    public WorkerStatisticViewModel(IAppointmentService appointmentService, ISessionGuard sessionGuard)
    {
        _appointmentService = appointmentService;
        _sessionGuard = sessionGuard;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
    }

    partial void OnSelectedServiceChanged(Service? value) => ApplyFilter();

    private async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        IsBusy = true;
        ErrorMessage = null;
        SelectedService = null;
        Services.Clear();
        Statistics.Clear();
        TotalPrice = 0;
        AppointmentCount = 0;
        try
        {
            var session = await _sessionGuard.EnsureWorkerAsync(cancellationToken: cancellationToken);
            if (!session.IsSuccess)
            {
                _workerId = null;
                _appointments = [];
                ErrorMessage = session.ErrorMessage;
                return;
            }

            var worker = session.Profile!;
            _workerId = worker.Id;

            var servicesResult = await _appointmentService.GetWorkerServicesAsync(cancellationToken);
            if (!servicesResult.IsSuccess)
            {
                ErrorMessage = servicesResult.Error!.Message;
                return;
            }

            foreach (var service in servicesResult.Value)
                Services.Add(service);

            var appointmentsResult = await _appointmentService.GetWorkerAppointmentsAsync(cancellationToken);
            if (!appointmentsResult.IsSuccess)
            {
                ErrorMessage = appointmentsResult.Error!.Message;
                return;
            }

            _appointments = appointmentsResult.Value;
            ApplyFilter();
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося завантажити статистику. Перевірте підключення та спробуйте ще раз.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ApplyFilter()
    {
        var rows = _appointments
            .Where(appointment => appointment.Status != AppointmentStatus.Cancelled)
            .SelectMany(appointment => appointment.AppointmentServices
                .Where(item => item.SalonWorkerId == _workerId)
                .Select(item => new WorkerStatisticRow(
                    appointment.Id,
                    item.ServiceId,
                    appointment.StartTime,
                    item.Service.Name,
                    appointment.Customer.User.ToString(),
                    item.Price,
                    appointment.Status)
                {
                    DiscountPercent = appointment.DiscountPercent
                }));

        if (SelectedService is not null)
            rows = rows.Where(row => row.ServiceId == SelectedService.Id);

        var filteredRows = rows.OrderByDescending(row => row.StartTime).ToArray();
        Statistics.Clear();
        foreach (var row in filteredRows)
            Statistics.Add(row);

        TotalPrice = filteredRows.Sum(row => row.Price);
        AppointmentCount = filteredRows.Select(row => row.AppointmentId).Distinct().Count();
    }
}
