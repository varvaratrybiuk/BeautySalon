using BeautySalon.Services;
using BeautySalonDB.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Data.Common;

namespace BeautySalon.ViewModels.ManagerViewModels;

public enum ManagerStatisticsCategory
{
    Salon,
    Customer
}

public sealed record ManagerStatisticsOption(int Id, string Name);

public partial class ManagerStatisticsViewModel : ObservableObject
{
    private readonly ISalonManagementService _salonManagementService;
    private IReadOnlyList<Appointment> _appointments = [];
    private IReadOnlyList<SalonLocation> _locations = [];
    private IReadOnlyList<BeautySalonDB.Models.Customer> _customers = [];

    public ObservableCollection<ManagerStatisticsOption> Options { get; } = [];
    public ObservableCollection<ManagerCustomerStatisticsRow> Rows { get; } = [];
    public IAsyncRelayCommand LoadCommand { get; }
    public IReadOnlyDictionary<ManagerStatisticsCategory, string> Categories { get; } =
    Enum.GetValues<ManagerStatisticsCategory>()
        .ToDictionary(c => c, ToUkrainianName);

    private static string ToUkrainianName(ManagerStatisticsCategory category) => category switch
    {
        ManagerStatisticsCategory.Salon => "Салон",
        ManagerStatisticsCategory.Customer => "Клієнт",
        _ => throw new ArgumentOutOfRangeException(nameof(category), category, null)
    };

    [ObservableProperty]
    private ManagerStatisticsCategory _selectedCategory;

    [ObservableProperty]
    private ManagerStatisticsOption? _selectedOption;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReady))]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private decimal _averagePrice;

    public bool IsReady => !IsBusy;

    public ManagerStatisticsViewModel(ISalonManagementService salonManagementService)
    {
        _salonManagementService = salonManagementService;
        LoadCommand = new AsyncRelayCommand(LoadAsync);
    }
    partial void OnSelectedCategoryChanged(ManagerStatisticsCategory value) => LoadOptions();
    partial void OnSelectedOptionChanged(ManagerStatisticsOption? value) => ApplySelection();

    private async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var result = await _salonManagementService.GetStatisticsDataAsync(cancellationToken);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error!.Message;
                return;
            }

            _appointments = result.Value.Appointments;
            _locations = result.Value.Locations;
            _customers = result.Value.Customers;
            LoadOptions();
        }
        catch (DbException)
        {
            ErrorMessage = "Не вдалося завантажити статистику. Перевірте підключення до бази даних.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void LoadOptions()
    {
        Options.Clear();
        SelectedOption = null;
        if (SelectedCategory == ManagerStatisticsCategory.Salon)
        {
            foreach (var location in _locations)
                Options.Add(new ManagerStatisticsOption(location.Id, $"{location.City}, {location.StreetName}"));
        }
        else
        {
            foreach (var customer in _customers)
                Options.Add(new ManagerStatisticsOption(customer.Id, customer.User.ToString()));
        }

        SelectedOption = Options.FirstOrDefault();
    }

    private void ApplySelection()
    {
        Rows.Clear();
        AveragePrice = 0;
        if (SelectedOption is null)
            return;

        var records = _appointments
            .Where(appointment => appointment.Status != BeautySalonDB.Enum.AppointmentStatus.Cancelled)
            .SelectMany(appointment => appointment.AppointmentServices.Select(item => new
            {
                appointment.StartTime,
                appointment.Status,
                appointment.CustomerId,
                appointment.DiscountPercent,
                item.SalonWorker.SalonId,
                ServiceName = item.Service.Name,
                WorkerName = item.SalonWorker.User.ToString(),
                item.Price
            }));

        records = SelectedCategory == ManagerStatisticsCategory.Salon
            ? records.Where(record => record.SalonId == SelectedOption.Id)
            : records.Where(record => record.CustomerId == SelectedOption.Id);

        var selectedRecords = records.OrderByDescending(record => record.StartTime).ToArray();
        foreach (var record in selectedRecords)
            Rows.Add(new ManagerCustomerStatisticsRow(record.ServiceName, record.WorkerName, record.StartTime, record.Price, record.Status)
            {
                DiscountPercent = record.DiscountPercent
            });

        if (selectedRecords.Length > 0)
            AveragePrice = selectedRecords.Average(record => record.Price);
    }
}
