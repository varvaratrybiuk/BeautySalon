using BeautySalon.Guards;
using BeautySalonDB.Enum;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Data.Common;

namespace BeautySalon.ViewModels.WorkerViewModels;

public sealed record WorkerAppointmentRow(
    int Id,
    DateTime StartTime,
    string CustomerName,
    string ServiceName,
    decimal Price,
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

public partial class WorkerScheduleViewModel : ObservableObject
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly ISessionGuard _sessionGuard;
    private int? _workerId;
    private IReadOnlyList<Appointment> _allAppointments = [];

    public ObservableCollection<WorkerAppointmentRow> Appointments { get; } = [];
    public IAsyncRelayCommand LoadCommand { get; }
    public IRelayCommand ShowAllCommand { get; }
    public IAsyncRelayCommand CompleteCommand { get; }

    [ObservableProperty]
    
    private DateTime? _selectedDate;

    [ObservableProperty]
    private WorkerAppointmentRow? _selectedAppointment;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _successMessage;

    public bool IsReady => !IsBusy;

    public WorkerScheduleViewModel(IAppointmentRepository appointmentRepository, ISessionGuard sessionGuard)
    {
        _appointmentRepository = appointmentRepository;
        _sessionGuard = sessionGuard;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
        ShowAllCommand = new RelayCommand(() => SelectedDate = null);
        CompleteCommand = new AsyncRelayCommand(CompleteAsync, CanComplete);
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(IsReady));
        CompleteCommand.NotifyCanExecuteChanged();
    }

    partial void OnSelectedDateChanged(DateTime? value) => ApplyDateFilter();
    partial void OnSelectedAppointmentChanged(WorkerAppointmentRow? value) => CompleteCommand.NotifyCanExecuteChanged();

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
            _allAppointments = await _appointmentRepository.GetForWorkerAsync(_workerId.Value, cancellationToken);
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
            var completed = await _appointmentRepository.CompleteBookedForWorkerAsync(
                SelectedAppointment.Id,
                _workerId.Value,
                cancellationToken);
            if (!completed)
            {
                ErrorMessage = "Цей запис не можна позначити виконаним. Оновіть список і спробуйте ще раз.";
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
        _allAppointments = await _appointmentRepository.GetForWorkerAsync(_workerId!.Value, cancellationToken);
        ApplyDateFilter();
    }

    private void ApplyDateFilter()
    {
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
                    appointment.Status));
            }
        }

        CompleteCommand.NotifyCanExecuteChanged();
    }
}
