using BeautySalon.Services;
using BeautySalonDB.Enum;
using BeautySalonDB.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Data.Common;

namespace BeautySalon.ViewModels.CustomerViewModels;


public partial class CustomerStatisticViewModel : ObservableObject
{
    private readonly IAppointmentService _appointmentService;
    private IReadOnlyList<Appointment> _appointments = [];

    public ObservableCollection<Service> Services { get; } = [];
    public ObservableCollection<CustomerStatisticRow> Statistics { get; } = [];
    public IAsyncRelayCommand LoadCommand { get; }

    [ObservableProperty]
    private Service? _selectedService;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private decimal _totalPrice;

    [ObservableProperty]
    private int _appointmentCount;

    public bool IsReady => !IsBusy;

    public CustomerStatisticViewModel(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
    }

    partial void OnIsBusyChanged(bool value) => OnPropertyChanged(nameof(IsReady));

    partial void OnSelectedServiceChanged(Service? value) => ApplyServiceFilter();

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
            var result = await _appointmentService.GetCustomerAppointmentsAsync(cancellationToken);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error!.Message;
                _appointments = [];
                return;
            }

            _appointments = result.Value;
            foreach (var service in _appointments
                         .Where(appointment => appointment.Status != AppointmentStatus.Cancelled)
                         .SelectMany(appointment => appointment.AppointmentServices)
                         .Select(item => item.Service)
                         .DistinctBy(service => service.Id)
                         .OrderBy(service => service.Name))
            {
                Services.Add(service);
            }

            ApplyServiceFilter();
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

    private void ApplyServiceFilter()
    {
        var rows = _appointments
            .Where(appointment => appointment.Status != AppointmentStatus.Cancelled)
            .SelectMany(appointment => appointment.AppointmentServices.Select(item => new CustomerStatisticRow(
                appointment.Id,
                item.ServiceId,
                appointment.StartTime,
                item.Service.Name,
                item.SalonWorker.User.ToString(),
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
