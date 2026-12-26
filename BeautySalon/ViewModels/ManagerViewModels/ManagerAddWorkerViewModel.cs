using BeautySalon.Attributes;
using BeautySalon.Guards;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Data.Common;

namespace BeautySalon.ViewModels.ManagerViewModels;

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

public partial class ManagerAddWorkerViewModel : ObservableValidator
{
    private readonly IUserRepository _userRepository;
    private readonly ISalonLocationRepository _locationRepository;
    private readonly IServiceRepository _serviceRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly ISessionGuard _sessionGuard;

    public ObservableCollection<SalonLocation> Locations { get; } = [];
    public ObservableCollection<Service> Services { get; } = [];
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
    private DateTime? _birthDate;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Оберіть локацію.")]
    private SalonLocation? _selectedLocation;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Оберіть послугу.")]
    private Service? _selectedService;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReady))]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _successMessage;

    public bool IsReady => !IsBusy;
    public DateTime LatestBirthDate => DateTime.Today;

    public ManagerAddWorkerViewModel(
        IUserRepository userRepository,
        ISalonLocationRepository locationRepository,
        IServiceRepository serviceRepository,
        IPasswordHasher<User> passwordHasher,
        ISessionGuard sessionGuard)
    {
        _userRepository = userRepository;
        _locationRepository = locationRepository;
        _serviceRepository = serviceRepository;
        _passwordHasher = passwordHasher;
        _sessionGuard = sessionGuard;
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
            var manager = _sessionGuard.EnsureManager();
            if (!manager.IsSuccess)
            {
                ErrorMessage = manager.ErrorMessage;
                return;
            }

            Locations.Clear();
            foreach (var location in await _locationRepository.GetActiveAsync(cancellationToken))
                Locations.Add(location);

            Services.Clear();
            foreach (var service in await _serviceRepository.GetActiveAsync(cancellationToken))
                Services.Add(service);

            SelectedLocation = Locations.FirstOrDefault();
            SelectedService = Services.FirstOrDefault();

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

        var manager = _sessionGuard.EnsureManager();
        if (!manager.IsSuccess)
        {
            ErrorMessage = manager.ErrorMessage;
            return;
        }

        ValidateAllProperties();
        if (HasErrors)
            return;

        if (BirthDate!.Value.Date > DateTime.Today)
        {
            ErrorMessage = "Дата народження не може бути в майбутньому.";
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
            var duplicate = await _userRepository.IsPhoneNumberInUseAsync(normalizedPhoneNumber, cancellationToken: cancellationToken);
            if (duplicate)
            {
                ErrorMessage = "Обліковий запис із цим номером телефону вже існує.";
                return;
            }

            var user = User.CreateWorker(
                FirstName.Trim(),
                LastName.Trim(),
                normalizedPhoneNumber,
                BirthDate.Value,
                SelectedLocation!.Id,
                Position.Trim(),
                [SelectedService!]);

            user.SetPasswordHash(_passwordHasher.HashPassword(user, InitialPassword));
            _userRepository.Add(user);
            await _userRepository.SaveChangesAsync(cancellationToken);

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

