using BeautySalon.Services;
using BeautySalonDB.Enum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Data.Common;

namespace BeautySalon.ViewModels.CustomerViewModels;

public partial class DeleteOrderViewModel : ObservableObject
{
    private readonly IAppointmentService _appointmentService;

    public ObservableCollection<CustomerAppointmentRow> Appointments { get; } = [];
    public IAsyncRelayCommand LoadCommand { get; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CancelCommand))]
    private CustomerAppointmentRow? _selectedAppointment;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReady))]
    [NotifyCanExecuteChangedFor(nameof(CancelCommand))]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _successMessage;

    public bool IsReady => !IsBusy;

    public DeleteOrderViewModel(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
    }

    partial void OnSelectedAppointmentChanged(CustomerAppointmentRow? value)
    {
        ErrorMessage = null;
        SuccessMessage = null;
    }

    private bool CanCancel() =>
        !IsBusy && SelectedAppointment?.Status == AppointmentStatus.Booked;

    private async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        IsBusy = true;
        ErrorMessage = null;
        SuccessMessage = null;
        try
        {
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

    [RelayCommand(CanExecute = nameof(CanCancel))]
    private async Task CancelAsync(CancellationToken cancellationToken)
    {
        ErrorMessage = null;
        SuccessMessage = null;
        if (SelectedAppointment is null)
        {
            ErrorMessage = "Оберіть запис, який потрібно скасувати.";
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _appointmentService.CancelCustomerAppointmentAsync(SelectedAppointment.Id, cancellationToken);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error!.Message;
                await RefreshAppointmentsAsync(cancellationToken);
                return;
            }

            SelectedAppointment = null;
            await RefreshAppointmentsAsync(cancellationToken);
            SuccessMessage = "Запис успішно скасовано.";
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
        var result = await _appointmentService.GetCustomerAppointmentsAsync(cancellationToken);
        if (!result.IsSuccess)
        {
            Appointments.Clear();
            ErrorMessage = result.Error!.Message;
            return;
        }

        Appointments.Clear();
        foreach (var appointment in result.Value.Where(appointment =>
                     appointment.Status == AppointmentStatus.Booked && appointment.StartTime > DateTime.Now))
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
