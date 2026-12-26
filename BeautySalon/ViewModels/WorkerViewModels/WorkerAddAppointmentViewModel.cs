using BeautySalon.Attributes;
using BeautySalon.Guards;
using BeautySalonDB.Enum;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;

namespace BeautySalon.ViewModels.WorkerViewModels;

public partial class WorkerAddAppointmentViewModel : ObservableValidator
{
    private readonly IUserRepository _userRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly ISessionGuard _sessionGuard;

    public ObservableCollection<Service> Services { get; } = [];
    public IAsyncRelayCommand LoadCommand { get; }

    [ObservableProperty]
    private Service? _selectedService;

    [ObservableProperty]
    private string _customerPhoneNumber = string.Empty;

    [ObservableProperty]
    private DateTime? _appointmentDate = DateTime.Today;

    [ObservableProperty]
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

    public WorkerAddAppointmentViewModel(
        IUserRepository userRepository,
        IAppointmentRepository appointmentRepository,
        ISessionGuard sessionGuard)
    {
        _userRepository = userRepository;
        _appointmentRepository = appointmentRepository;
        _sessionGuard = sessionGuard;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
    }


    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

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

    private async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        IsBusy = true;
        ErrorMessage = null;
        Services.Clear();
        try
        {
            var session = await _sessionGuard.EnsureWorkerAsync(cancellationToken: cancellationToken);
            if (!session.IsSuccess)
            {
                ErrorMessage = session.ErrorMessage;
                return;
            }

            foreach (var service in session.Profile!.Services.OrderBy(service => service.Name))
                Services.Add(service);
            SelectedService = Services.FirstOrDefault();
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося завантажити послуги працівника. Перевірте підключення та спробуйте ще раз.";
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

        if (SelectedService is null || AppointmentDate is null || string.IsNullOrWhiteSpace(CustomerPhoneNumber))
        {
            ErrorMessage = "Оберіть послугу, вкажіть телефон клієнта, дату та час.";
            return;
        }

        if (AppointmentDate.Value.Date < DateTime.Today)
        {
            ErrorMessage = "Оберіть сьогоднішню або майбутню дату.";
            return;
        }

        if (!ValidPhoneNumberAttribute.TryNormalizePhoneNumber(CustomerPhoneNumber, out var phoneNumber))
        {
            ErrorMessage = "Введіть коректний номер телефону клієнта.";
            return;
        }

        if (!TimeOnly.TryParseExact(StartTime, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time))
        {
            ErrorMessage = "Вкажіть час у форматі HH:mm, наприклад 09:30.";
            return;
        }

        var startTime = AppointmentDate.Value.Date.Add(time.ToTimeSpan());
        if (startTime <= DateTime.Now)
        {
            ErrorMessage = "Оберіть час у майбутньому.";
            return;
        }

        IsBusy = true;
        try
        {
            var session = await _sessionGuard.EnsureWorkerAsync(cancellationToken: cancellationToken);
            if (!session.IsSuccess)
            {
                ErrorMessage = session.ErrorMessage;
                return;
            }

            var worker = session.Profile!;
            var service = worker.Services.SingleOrDefault(item => item.Id == SelectedService.Id);
            if (service is null)
            {
                ErrorMessage = "Обрана послуга більше не надається цим працівником. Оновіть список послуг.";
                return;
            }

            var user = await _userRepository.GetActiveByPhoneNumberAsync(phoneNumber, cancellationToken);
            if (user?.Customer is not { IsActive: true } customer || user.Role != UserRole.Customer)
            {
                ErrorMessage = "Активного клієнта з таким номером телефону не знайдено.";
                return;
            }

            var endTime = startTime.Add(service.Duration.ToTimeSpan());
            if (await _appointmentRepository.IsWorkerBusyAsync(worker.Id, startTime, endTime, cancellationToken))
            {
                ErrorMessage = "Цей час зайнятий. Оберіть інший час.";
                return;
            }

            _appointmentRepository.Add(Appointment.CreateBooked(customer.Id, startTime, service.Id, worker.Id, service.Price));
            await _appointmentRepository.SaveChangesAsync(cancellationToken);
            SuccessMessage = "Запис успішно створено.";
            CustomerPhoneNumber = string.Empty;
        }
        catch (DbUpdateException)
        {
            ErrorMessage = "Не вдалося зберегти запис. Перевірте дані та спробуйте ще раз.";
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося створити запис. Перевірте підключення до бази даних.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
