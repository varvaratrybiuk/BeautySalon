using BeautySalon.Attributes;
using BeautySalon.Services;
using BeautySalonDB.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data.Common;

namespace BeautySalon.ViewModels.ManagerViewModels;

public partial class ManagerUpdateWorkerViewModel : ObservableValidator
{
    private readonly IStaffManagementService _staffService;

    public ObservableCollection<SalonWorker> Workers { get; } = [];
    public ObservableCollection<ServiceSelectionOption> ServiceOptions { get; } = [];
    public ObservableCollection<WorkerScheduleEditorItem> ScheduleDays { get; } = WorkerEditorOptions.CreateScheduleDays();
    public IAsyncRelayCommand LoadCommand { get; }

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Оберіть працівника.")]
    private SalonWorker? _selectedWorker;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Вкажіть ім'я.")]
    [MaxLength(25, ErrorMessage = "Ім'я має містити не більше 25 символів.")]
    private string _firstName = string.Empty;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Вкажіть прізвище.")]
    [MaxLength(50, ErrorMessage = "Прізвище має містити не більше 50 символів.")]
    private string _lastName = string.Empty;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Вкажіть номер телефону.")]
    [ValidPhoneNumber]
    private string _phoneNumber = string.Empty;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Вкажіть дату народження.")]
    [BirthDate]
    private DateTime? _birthDate;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReady))]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _successMessage;

    public bool IsReady => !IsBusy;
    public DateTime LatestBirthDate => DateTime.Today;

    private bool _suppressMessageReset;

    public ManagerUpdateWorkerViewModel(IStaffManagementService staffService)
    {
        _staffService = staffService;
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

    partial void OnSelectedWorkerChanged(SalonWorker? value)
    {
        _suppressMessageReset = true;
        try
        {
            ErrorMessage = null;
            SuccessMessage = null;
            FirstName = value?.User.FirstName ?? string.Empty;
            LastName = value?.User.LastName ?? string.Empty;
            PhoneNumber = value?.User.PhoneNumber ?? string.Empty;
            BirthDate = value?.User.BirthDate;
            foreach (var option in ServiceOptions)
                option.IsSelected = value?.Services.Any(service => service.Id == option.Service.Id) == true;
            WorkerEditorOptions.LoadSchedule(ScheduleDays, value?.Schedules ?? []);
            ClearErrors();
        }
        finally
        {
            _suppressMessageReset = false;
        }
    }

    private async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var optionsResult = await _staffService.GetCreationOptionsAsync(cancellationToken);
            if (!optionsResult.IsSuccess)
            {
                ErrorMessage = optionsResult.Error.Message;
                return;
            }

            ServiceOptions.Clear();
            foreach (var service in optionsResult.Value.Services)
                ServiceOptions.Add(new ServiceSelectionOption(service));

            var result = await _staffService.GetWorkersAsync(cancellationToken);
            if (!result.IsSuccess)
            {
                Workers.Clear();
                ErrorMessage = result.Error!.Message;
                return;
            }

            _suppressMessageReset = true;
            try
            {
                Workers.Clear();
                foreach (var worker in result.Value)
                    Workers.Add(worker);
                SelectedWorker = Workers.FirstOrDefault();
                ClearErrors();
            }
            finally
            {
                _suppressMessageReset = false;
            }
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося завантажити працівників. Перевірте підключення до бази даних.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        ErrorMessage = null;
        SuccessMessage = null;

        ValidateAllProperties();
        if (HasErrors)
            return;

        var selectedServiceIds = ServiceOptions.Where(option => option.IsSelected).Select(option => option.Service.Id).ToArray();
        if (selectedServiceIds.Length == 0)
        {
            ErrorMessage = "Оберіть хоча б одну послугу.";
            return;
        }

        if (!WorkerEditorOptions.TryGetScheduleEntries(ScheduleDays, out var schedules, out var scheduleError))
        {
            ErrorMessage = scheduleError;
            return;
        }

        IsBusy = true;
        try
        {
            var updatedWorkerId = SelectedWorker.Id;

            var result = await _staffService.UpdateWorkerAsync(
                new UpdateWorkerRequest(
                    updatedWorkerId,
                    FirstName,
                    LastName,
                    PhoneNumber,
                    BirthDate!.Value,
                    selectedServiceIds,
                    schedules),
                cancellationToken);

            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error!.Message;
                return;
            }

            await LoadAsync(cancellationToken);

            _suppressMessageReset = true;
            try
            {
                SelectedWorker = Workers.FirstOrDefault(w => w.Id == updatedWorkerId) ?? Workers.FirstOrDefault();
                SuccessMessage = "Дані працівника успішно оновлено.";
            }
            finally
            {
                _suppressMessageReset = false;
            }
        }
        catch (DbUpdateException)
        {
            ErrorMessage = "Не вдалося зберегти зміни працівника.";
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося оновити працівника. Перевірте підключення до бази даних.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}