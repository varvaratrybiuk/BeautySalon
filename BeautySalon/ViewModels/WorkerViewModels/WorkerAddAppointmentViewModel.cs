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
using System.ComponentModel.DataAnnotations;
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
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Оберіть послугу.")]
    private Service? _selectedService;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Вкажіть телефон клієнта.")]
    [ValidPhoneNumber]
    private string _customerPhoneNumber = string.Empty;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Оберіть дату.")]
    private DateTime? _appointmentDate = DateTime.Today;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Вкажіть час.")]
    [TimeFormat("HH:mm", ErrorMessage = "Вкажіть час у форматі HH:mm, наприклад 09:30.")]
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

    private bool _suppressMessageReset;

    public WorkerAddAppointmentViewModel(
        IUserRepository userRepository,
        IAppointmentRepository appointmentRepository,
        ISessionGuard sessionGuard)
    {
        _userRepository = userRepository;
        _appointmentRepository = appointmentRepository;
        _sessionGuard = sessionGuard;
        LoadCommand = new AsyncRelayCommand(LoadAsync);

        ErrorsChanged += (_, _) => OnPropertyChanged("Item[]");
    }

    public string? this[string propertyName] =>
        GetErrors(propertyName).FirstOrDefault()?.ErrorMessage;

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (_suppressMessageReset)
            return;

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

            _suppressMessageReset = true;
            try
            {
                SelectedService = Services.FirstOrDefault();
                ClearErrors();
            }
            finally
            {
                _suppressMessageReset = false;
            }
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

        ValidateAllProperties();
        if (HasErrors)
            return;

        if (AppointmentDate!.Value.Date < DateTime.Today)
        {
            ErrorMessage = "Оберіть сьогоднішню або майбутню дату.";
            return;
        }

        if (!ValidPhoneNumberAttribute.TryNormalizePhoneNumber(CustomerPhoneNumber, out var phoneNumber))
        {
            ErrorMessage = "Введіть коректний номер телефону клієнта.";
            return;
        }

        var time = TimeOnly.ParseExact(StartTime, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None);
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
            var service = worker.Services.SingleOrDefault(item => item.Id == SelectedService!.Id);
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

            _suppressMessageReset = true;
            try
            {
                CustomerPhoneNumber = string.Empty;
                ClearErrors(nameof(CustomerPhoneNumber));
                SuccessMessage = "Запис успішно створено.";
            }
            finally
            {
                _suppressMessageReset = false;
            }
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
