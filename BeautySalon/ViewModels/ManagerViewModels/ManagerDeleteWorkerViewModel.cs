using BeautySalon.Services;
using BeautySalonDB.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Data.Common;

namespace BeautySalon.ViewModels.ManagerViewModels;

using System.ComponentModel;

public partial class ManagerDeleteWorkerViewModel : ObservableObject
{
    private readonly IStaffManagementService _staffService;
    private readonly ISalonManagementService _salonManagementService;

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
        IStaffManagementService staffService,
        ISalonManagementService salonManagementService)
    {
        _staffService = staffService;
        _salonManagementService = salonManagementService;
        LoadCommand = new AsyncRelayCommand(ct => LoadAsync(preserveSuccessMessage: false, cancellationToken: ct));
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
            var workersResult = await _staffService.GetWorkersAsync(cancellationToken);
            if (!workersResult.IsSuccess)
            {
                ResetLoadedData();
                ErrorMessage = workersResult.Error.Message;
                return;
            }

            var statisticsResult = await _salonManagementService.GetStatisticsDataAsync(cancellationToken);
            if (!statisticsResult.IsSuccess)
            {
                ResetLoadedData();
                ErrorMessage = statisticsResult.Error.Message;
                return;
            }

            _averageRows = BuildAverageRows(statisticsResult.Value.Appointments);

            _suppressMessageReset = true;
            try
            {
                Workers.Clear();
                foreach (var worker in workersResult.Value)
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

    private void ResetLoadedData()
    {
        _averageRows = [];
        Workers.Clear();
        Averages.Clear();
    }

    [RelayCommand]
    private async Task DeactivateAsync(CancellationToken cancellationToken)
    {
        ErrorMessage = null;
        SuccessMessage = null;
        if (SelectedWorker is null)
        {
            ErrorMessage = "Оберіть працівника.";
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _staffService.DeactivateWorkerAsync(SelectedWorker.Id, cancellationToken);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error!.Message;
                return;
            }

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

    private static ManagerWorkerAverageRow[] BuildAverageRows(IEnumerable<Appointment> appointments) =>
        [.. appointments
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
                group.Average(item => item.Price)))];
}
