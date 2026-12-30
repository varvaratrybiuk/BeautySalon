using BeautySalon.Services;
using BeautySalon.ViewModels;
using BeautySalonDB.Enum;
using BeautySalonDB.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Data.Common;

namespace BeautySalon.ViewModels.CustomerViewModels;

public partial class SeeAllMyOrdersViewModel : ObservableObject
{
    private readonly IAppointmentService _appointmentService;
    private IReadOnlyList<Appointment> _allAppointments = [];

    public ObservableCollection<CustomerAppointmentRow> Appointments { get; } = [];
    public IAsyncRelayCommand LoadCommand { get; }

    [ObservableProperty]
    private DateTime? _selectedDate;

    [ObservableProperty]
    private IReadOnlyList<DateTime> _busyDates = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReady))]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    public bool IsReady => !IsBusy;

    public SeeAllMyOrdersViewModel(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
    }


    partial void OnSelectedDateChanged(DateTime? value) => ApplyDateFilter();

    private async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var result = await _appointmentService.GetCustomerAppointmentsAsync(cancellationToken);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error.Message;
                return;
            }

            _allAppointments = result.Value;
            ApplyDateFilter();
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося завантажити записи. Перевірте підключення та спробуйте ще раз.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void ShowAll() => SelectedDate = null;

    private void ApplyDateFilter()
    {
        BusyDates = [.. _allAppointments
            .Where(appointment => appointment.Status == AppointmentStatus.Booked)
            .Select(appointment => appointment.StartTime.Date)
            .Distinct()
            .OrderBy(date => date)];


        var appointments = SelectedDate is null
            ? _allAppointments
            : _allAppointments.Where(appointment => appointment.StartTime.Date == SelectedDate.Value.Date).ToArray();

        Appointments.Clear();
        foreach (var appointment in appointments)
        {
            Appointments.Add(new CustomerAppointmentRow(
                appointment.Id,
                appointment.StartTime,
                string.Join(", ", appointment.AppointmentServices.Select(item => item.Service.Name)),
                string.Join(", ", appointment.AppointmentServices.Select(item => item.SalonWorker.User.ToString()).Distinct()),
                appointment.AppointmentServices.Sum(item => item.Price),
                appointment.Status)
            {
                DiscountPercent = appointment.DiscountPercent
            });
        }
    }
}
