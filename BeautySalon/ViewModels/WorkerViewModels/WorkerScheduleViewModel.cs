using BeautySalon.Guards;
using BeautySalon.Services;
using BeautySalonDB.Enum;
using BeautySalonDB.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Data.Common;

namespace BeautySalon.ViewModels.WorkerViewModels;

public partial class WorkerScheduleViewModel : ObservableObject
{
    private readonly ISessionGuard _sessionGuard;
    private readonly IAppointmentService _appointmentService;
    private int? _workerId;
    private IReadOnlyList<Appointment> _allAppointments = [];

    public ObservableCollection<WorkerAppointmentRow> Appointments { get; } = [];
    public IAsyncRelayCommand LoadCommand { get; }

    [ObservableProperty]
    private IReadOnlyList<DateTime> _busyDates = [];

    [ObservableProperty]
    private DateTime? _selectedDate;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CompleteCommand))]
    private WorkerAppointmentRow? _selectedAppointment;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReady))]
    [NotifyCanExecuteChangedFor(nameof(CompleteCommand))]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _successMessage;

    public bool IsReady => !IsBusy;

    public WorkerScheduleViewModel(
        ISessionGuard sessionGuard,
        IAppointmentService appointmentService)
    {
        _sessionGuard = sessionGuard;
        _appointmentService = appointmentService;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
    }


    partial void OnSelectedDateChanged(DateTime? value) => ApplyDateFilter();

    private bool CanComplete() => !IsBusy
        && SelectedAppointment is { Status: AppointmentStatus.Booked, StartTime: var startTime }
        && startTime <= DateTime.Now;

    private async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        IsBusy = true;
        ErrorMessage = null;
        SuccessMessage = null;
        try
        {
            var session = await _sessionGuard.EnsureWorkerAsync(cancellationToken: cancellationToken);
            if (!session.IsSuccess)
            {
                _workerId = null;
                _allAppointments = [];
                ApplyDateFilter();
                ErrorMessage = session.ErrorMessage;
                return;
            }

            _workerId = session.Profile!.Id;
            var appointments = await _appointmentService.GetWorkerAppointmentsAsync(cancellationToken);
            if (!appointments.IsSuccess)
            {
                _allAppointments = [];
                ErrorMessage = appointments.Error!.Message;
                ApplyDateFilter();
                return;
            }

            _allAppointments = appointments.Value;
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
    public void ShowAll() => SelectedDate = null;

    [RelayCommand(CanExecute = nameof(CanComplete))]
    private async Task CompleteAsync(CancellationToken cancellationToken)
    {
        ErrorMessage = null;
        SuccessMessage = null;
        if (_workerId is null || SelectedAppointment is null)
        {
            ErrorMessage = "Оберіть виконаний запис.";
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _appointmentService.CompleteWorkerAppointmentAsync(SelectedAppointment.Id, cancellationToken);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error!.Message;
                await RefreshAsync(cancellationToken);
                return;
            }

            SuccessMessage = "Запис позначено виконаним.";
            SelectedAppointment = null;
            await RefreshAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            ErrorMessage = "Не вдалося оновити статус запису.";
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося зберегти зміни. Перевірте підключення до бази даних.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task RefreshAsync(CancellationToken cancellationToken)
    {
        var result = await _appointmentService.GetWorkerAppointmentsAsync(cancellationToken);
        if (!result.IsSuccess)
        {
            _allAppointments = [];
            ErrorMessage = result.Error!.Message;
        }
        else
        {
            _allAppointments = result.Value;
        }

        ApplyDateFilter();
    }

    private void ApplyDateFilter()
    {
        BusyDates = [.. _allAppointments
            .Where(appointment => appointment.Status == AppointmentStatus.Booked
                && appointment.AppointmentServices.Any(item => item.SalonWorkerId == _workerId))
            .Select(appointment => appointment.StartTime.Date)
            .Distinct()
            .OrderBy(date => date)];

        var appointments = SelectedDate is null
            ? _allAppointments
            : _allAppointments.Where(appointment => appointment.StartTime.Date == SelectedDate.Value.Date).ToArray();

        Appointments.Clear();
        foreach (var appointment in appointments)
        {
            foreach (var item in appointment.AppointmentServices.Where(item => item.SalonWorkerId == _workerId))
            {
                Appointments.Add(new WorkerAppointmentRow(
                    appointment.Id,
                    appointment.StartTime,
                    appointment.Customer.User.ToString(),
                    item.Service.Name,
                    item.Price,
                    appointment.Status)
                {
                    DiscountPercent = appointment.DiscountPercent
                });
            }
        }

        CompleteCommand.NotifyCanExecuteChanged();
    }
}
