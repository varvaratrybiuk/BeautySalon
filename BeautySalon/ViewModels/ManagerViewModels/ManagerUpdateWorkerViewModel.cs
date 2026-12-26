using BeautySalon.Attributes;
using BeautySalon.Guards;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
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
    private readonly IUserRepository _userRepository;
    private readonly ISalonWorkerRepository _workerRepository;
    private readonly ISessionGuard _sessionGuard;

    public ObservableCollection<SalonWorker> Workers { get; } = [];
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

    public ManagerUpdateWorkerViewModel(
        IUserRepository userRepository,
        ISalonWorkerRepository workerRepository,
        ISessionGuard sessionGuard)
    {
        _userRepository = userRepository;
        _workerRepository = workerRepository;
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
            var manager = _sessionGuard.EnsureManager();
            if (!manager.IsSuccess)
            {
                Workers.Clear();
                ErrorMessage = manager.ErrorMessage;
                return;
            }

            var workers = await _workerRepository.GetActiveForManagerAsync(cancellationToken);

            _suppressMessageReset = true;
            try
            {
                Workers.Clear();
                foreach (var worker in workers)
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
            if (await _userRepository.IsPhoneNumberInUseAsync(
                    normalizedPhoneNumber,
                    SelectedWorker!.UserId,
                    cancellationToken))
            {
                ErrorMessage = "Обліковий запис із цим номером телефону вже існує.";
                return;
            }

            var trackedWorker = await _workerRepository.GetTrackedByIdAsync(SelectedWorker.Id, cancellationToken);
            if (trackedWorker is null)
            {
                ErrorMessage = "Працівника не знайдено або він уже неактивний.";
                return;
            }

            trackedWorker.User.UpdateProfile(
                FirstName.Trim(),
                LastName.Trim(),
                normalizedPhoneNumber,
                BirthDate.Value);
            await _workerRepository.SaveChangesAsync(cancellationToken);

            await LoadAsync(cancellationToken);

            _suppressMessageReset = true;
            try
            {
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