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

public partial class DeleteOrderViewModel : ObservableObject
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly ISessionGuard _sessionGuard;
    private int? _customerId;

    public ObservableCollection<CustomerAppointmentRow> Appointments { get; } = [];
    public IAsyncRelayCommand LoadCommand { get; }

    [ObservableProperty]
    private CustomerAppointmentRow? _selectedAppointment;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _successMessage;

    public bool IsReady => !IsBusy;
    public IAsyncRelayCommand CancelCommand { get; }

    public DeleteOrderViewModel(IAppointmentRepository appointmentRepository, ISessionGuard sessionGuard)
    {
        _appointmentRepository = appointmentRepository;
        _sessionGuard = sessionGuard;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
        CancelCommand = new AsyncRelayCommand(CancelAsync, CanCancel);
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(IsReady));
        CancelCommand.NotifyCanExecuteChanged();
    }

    partial void OnSelectedAppointmentChanged(CustomerAppointmentRow? value) => CancelCommand.NotifyCanExecuteChanged();

    private bool CanCancel() => !IsBusy && SelectedAppointment is not null;

    private async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        IsBusy = true;
        ErrorMessage = null;
        SuccessMessage = null;
        try
        {
            var session = await _sessionGuard.EnsureCustomerAsync(cancellationToken: cancellationToken);
            if (!session.IsSuccess)
            {
                _customerId = null;
                Appointments.Clear();
                ErrorMessage = session.ErrorMessage;
                return;
            }

            _customerId = session.Profile!.Id;
            await RefreshAppointmentsAsync(cancellationToken);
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

    private async Task CancelAsync(CancellationToken cancellationToken)
    {
        ErrorMessage = null;
        SuccessMessage = null;
        if (_customerId is null || SelectedAppointment is null)
        {
            ErrorMessage = "Оберіть запис, який потрібно скасувати.";
            return;
        }

        IsBusy = true;
        try
        {
            var cancelled = await _appointmentRepository.CancelBookedForCustomerAsync(
                SelectedAppointment.Id,
                _customerId.Value,
                cancellationToken);
            if (!cancelled)
            {
                ErrorMessage = "Запис не можна скасувати. Оновіть список і спробуйте ще раз.";
                await RefreshAppointmentsAsync(cancellationToken);
                return;
            }

            SuccessMessage = "Запис успішно скасовано.";
            SelectedAppointment = null;
            await RefreshAppointmentsAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            ErrorMessage = "Не вдалося скасувати запис. Оновіть список і спробуйте ще раз.";
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося скасувати запис. Перевірте підключення до бази даних.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task RefreshAppointmentsAsync(CancellationToken cancellationToken)
    {
        var appointments = await _appointmentRepository.GetForCustomerAsync(_customerId!.Value, cancellationToken);
        Appointments.Clear();
        foreach (var appointment in appointments.Where(appointment =>
                     appointment.Status == AppointmentStatus.Booked && appointment.StartTime > DateTime.Now))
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
