using BeautySalon.Guards;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Data.Common;

namespace BeautySalon.ViewModels.ManagerViewModels;

using System.ComponentModel;

public partial class ManagerDeleteWorkerViewModel : ObservableObject
{
    private readonly ISalonWorkerRepository _workerRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly ISessionGuard _sessionGuard;

    public ObservableCollection<SalonWorker> Workers { get; } = [];
    public ObservableCollection<ManagerWorkerAverageRow> Averages { get; } = [];
    public IAsyncRelayCommand LoadCommand { get; }

    [ObservableProperty]
    private SalonWorker? _selectedWorker;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReady))]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _successMessage;

    public bool IsReady => !IsBusy;

    private IReadOnlyList<ManagerWorkerAverageRow> _averageRows = [];
    private bool _suppressMessageReset;

    public ManagerDeleteWorkerViewModel(
        ISalonWorkerRepository workerRepository,
        IAppointmentRepository appointmentRepository,
        ISessionGuard sessionGuard)
    {
        _workerRepository = workerRepository;
        _appointmentRepository = appointmentRepository;
        _sessionGuard = sessionGuard;
        LoadCommand = new AsyncRelayCommand(() => LoadAsync());
    }

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (_suppressMessageReset)
            return;

        if (e.PropertyName is not (
            nameof(ErrorMessage) or
            nameof(SuccessMessage) or
            nameof(IsBusy) or
            nameof(IsReady)))
        {
            ErrorMessage = null;
            SuccessMessage = null;
        }
    }

    partial void OnSelectedWorkerChanged(SalonWorker? value)
    {
        Averages.Clear();
        if (value is null)
            return;

        foreach (var row in _averageRows.Where(row => row.WorkerId == value.Id))
            Averages.Add(row);
    }

    private async Task LoadAsync(bool preserveSuccessMessage = false, CancellationToken cancellationToken = default)
    {
        IsBusy = true;
        ErrorMessage = null;
        if (!preserveSuccessMessage)
            SuccessMessage = null;

        try
        {
            var manager = _sessionGuard.EnsureManager();
            if (!manager.IsSuccess)
            {
                Workers.Clear();
                Averages.Clear();
                ErrorMessage = manager.ErrorMessage;
                return;
            }

            var workers = await _workerRepository.GetActiveForManagerAsync(cancellationToken);
            var appointments = await _appointmentRepository.GetAllForManagerAsync(cancellationToken);
            _averageRows = appointments
                .SelectMany(appointment => appointment.AppointmentServices.Select(item => new
                {
                    WorkerId = item.SalonWorkerId,
                    WorkerName = item.SalonWorker.User.ToString(),
                    ServiceName = item.Service.Name,
                    item.Price
                }))
                .GroupBy(item => new { item.WorkerId, item.WorkerName, item.ServiceName })
                .Select(group => new ManagerWorkerAverageRow(
                    group.Key.WorkerId,
                    group.Key.ServiceName,
                    group.Key.WorkerName,
                    group.Average(item => item.Price)))
                .ToArray();

            _suppressMessageReset = true;
            try
            {
                Workers.Clear();
                foreach (var worker in workers)
                    Workers.Add(worker);
                SelectedWorker = Workers.FirstOrDefault();
            }
            finally
            {
                _suppressMessageReset = false;
            }
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося завантажити дані працівників. Перевірте підключення до бази даних.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task DeactivateAsync(CancellationToken cancellationToken)
    {
        ErrorMessage = null;
        SuccessMessage = null;
        var manager = _sessionGuard.EnsureManager();
        if (!manager.IsSuccess)
        {
            ErrorMessage = manager.ErrorMessage;
            return;
        }

        if (SelectedWorker is null)
        {
            ErrorMessage = "Оберіть працівника.";
            return;
        }

        IsBusy = true;
        try
        {
            var trackedWorker = await _workerRepository.GetTrackedByIdAsync(SelectedWorker.Id, cancellationToken);
            if (trackedWorker is null)
            {
                ErrorMessage = "Працівника не знайдено або він уже неактивний.";
                return;
            }

            trackedWorker.Deactivate();
            await _workerRepository.SaveChangesAsync(cancellationToken);
            SuccessMessage = "Працівника деактивовано.";
            await LoadAsync(preserveSuccessMessage: true, cancellationToken);
        }
        catch (DbUpdateException)
        {
            ErrorMessage = "Не вдалося деактивувати працівника.";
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
}

public sealed record ManagerWorkerAverageRow(int WorkerId, string ServiceName, string WorkerName, decimal AveragePrice);
