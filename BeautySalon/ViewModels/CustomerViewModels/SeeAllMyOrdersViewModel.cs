using BeautySalon.Guards;
using BeautySalonDB.Enum;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Data.Common;

namespace BeautySalon.ViewModels.CustomerViewModels;

public sealed record CustomerAppointmentRow(
    int Id,
    DateTime StartTime,
    string Services,
    string Workers,
    decimal TotalPrice,
    AppointmentStatus Status)
{
    public string StatusText => Status switch
    {
        AppointmentStatus.Booked => "Заплановано",
        AppointmentStatus.Completed => "Виконано",
        AppointmentStatus.Cancelled => "Скасовано",
        _ => Status.ToString()
    };
}

public partial class SeeAllMyOrdersViewModel : ObservableObject
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly ISessionGuard _sessionGuard;
    private IReadOnlyList<Appointment> _allAppointments = [];

    public ObservableCollection<CustomerAppointmentRow> Appointments { get; } = [];
    public IAsyncRelayCommand LoadCommand { get; }
    public IRelayCommand ShowAllCommand { get; }

    [ObservableProperty]
    private DateTime? _selectedDate;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    public bool IsReady => !IsBusy;

    public SeeAllMyOrdersViewModel(IAppointmentRepository appointmentRepository, ISessionGuard sessionGuard)
    {
        _appointmentRepository = appointmentRepository;
        _sessionGuard = sessionGuard;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
        ShowAllCommand = new RelayCommand(ShowAll);
    }

    partial void OnIsBusyChanged(bool value) => OnPropertyChanged(nameof(IsReady));

    partial void OnSelectedDateChanged(DateTime? value) => ApplyDateFilter();

    private async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var session = await _sessionGuard.EnsureCustomerAsync(cancellationToken: cancellationToken);
            if (!session.IsSuccess)
            {
                ErrorMessage = session.ErrorMessage;
                return;
            }

            _allAppointments = await _appointmentRepository.GetForCustomerAsync(session.Profile!.Id, cancellationToken);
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

    private void ShowAll() => SelectedDate = null;

    private void ApplyDateFilter()
    {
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
                appointment.Status));
        }
    }
}
