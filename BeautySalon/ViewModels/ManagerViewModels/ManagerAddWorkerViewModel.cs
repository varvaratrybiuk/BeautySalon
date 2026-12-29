using BeautySalon.Attributes;
using BeautySalon.Services;
using BeautySalonDB.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Data.Common;

namespace BeautySalon.ViewModels.ManagerViewModels;

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

public partial class ManagerAddWorkerViewModel : ObservableValidator
{
    private readonly IStaffManagementService _staffService;

    public ObservableCollection<SalonLocation> Locations { get; } = [];
    public ObservableCollection<ServiceSelectionOption> ServiceOptions { get; } = [];
    public ObservableCollection<WorkerScheduleEditorItem> ScheduleDays { get; } = WorkerEditorOptions.CreateScheduleDays();
    public IAsyncRelayCommand LoadCommand { get; }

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
    [Required(ErrorMessage = "Вкажіть початковий пароль.")]
    [StrongPassword]
    private string _initialPassword = string.Empty;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Вкажіть посаду.")]
    [MaxLength(150, ErrorMessage = "Посада має містити не більше 150 символів.")]
    private string _position = string.Empty;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Вкажіть дату народження.")]
    [BirthDate]
    private DateTime? _birthDate;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Оберіть локацію.")]
    private SalonLocation? _selectedLocation;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReady))]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _successMessage;

    public bool IsReady => !IsBusy;
    public DateTime LatestBirthDate => DateTime.Today;

    public ManagerAddWorkerViewModel(IStaffManagementService staffService)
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
        try
        {
            var result = await _staffService.GetCreationOptionsAsync(cancellationToken);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error!.Message;
                return;
            }

            Locations.Clear();
            foreach (var location in result.Value.Locations)
                Locations.Add(location);

            ServiceOptions.Clear();
            foreach (var service in result.Value.Services)
                ServiceOptions.Add(new ServiceSelectionOption(service));

            SelectedLocation = Locations.FirstOrDefault();

            ClearErrors();
            ErrorMessage = null;
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося завантажити локації та послуги. Перевірте підключення до бази даних.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task CreateAsync(CancellationToken cancellationToken)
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

        if (!ValidPhoneNumberAttribute.TryNormalizePhoneNumber(PhoneNumber, out var normalizedPhoneNumber))
        {
            ErrorMessage = "Введіть коректний номер телефону.";
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _staffService.AddWorkerAsync(
                new AddWorkerRequest(
                    FirstName,
                    LastName,
                    normalizedPhoneNumber,
                    InitialPassword,
                    Position,
                    BirthDate!.Value,
                    SelectedLocation!.Id,
                    selectedServiceIds,
                    schedules),
                cancellationToken);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error!.Message;
                return;
            }

            FirstName = string.Empty;
            LastName = string.Empty;
            PhoneNumber = string.Empty;
            InitialPassword = string.Empty;
            Position = string.Empty;
            BirthDate = null;

            ClearErrors();
            SuccessMessage = "Працівника успішно додано.";
        }
        catch (DbUpdateException)
        {
            ErrorMessage = "Не вдалося зберегти працівника. Перевірте введені дані.";
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося додати працівника. Перевірте підключення до бази даних.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}

