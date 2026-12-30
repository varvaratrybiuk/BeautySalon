using BeautySalon.Attributes;
using BeautySalon.Services;
using BeautySalonDB.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Globalization;
using ScheduleDayOfWeek = BeautySalonDB.Enum.DayOfWeek;

namespace BeautySalon.ViewModels.ManagerViewModels;

public sealed class ServiceSelectionOption(Service service) : ObservableObject
{
    private bool _isSelected;

    public Service Service { get; } = service;

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }
}

public sealed partial class WorkerScheduleEditorItem(ScheduleDayOfWeek dayOfWeek, string dayName) : ObservableValidator
{
    public ScheduleDayOfWeek DayOfWeek { get; } = dayOfWeek;
    public string DayName { get; } = dayName;

    [ObservableProperty]
    private bool _isWorking;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [TimeFormat("HH:mm", ErrorMessage = "Формат HH:mm.")]
    private string _startTime = "09:00";

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [TimeFormat("HH:mm", ErrorMessage = "Формат HH:mm.")]
    private string _endTime = "18:00";

    public bool TryValidateTimes(out string? errorMessage)
    {
        ClearErrors();
        ValidateProperty(StartTime, nameof(StartTime));
        ValidateProperty(EndTime, nameof(EndTime));

        if (HasErrors)
        {
            errorMessage = GetErrors().FirstOrDefault()?.ErrorMessage;
            return false;
        }

        errorMessage = null;
        return true;
    }
}

public static class WorkerEditorOptions
{
    private static readonly (ScheduleDayOfWeek Day, string Name)[] WeekDays =
    [
        (ScheduleDayOfWeek.Monday, "Понеділок"),
        (ScheduleDayOfWeek.Tuesday, "Вівторок"),
        (ScheduleDayOfWeek.Wednesday, "Середа"),
        (ScheduleDayOfWeek.Thursday, "Четвер"),
        (ScheduleDayOfWeek.Friday, "П'ятниця"),
        (ScheduleDayOfWeek.Saturday, "Субота"),
        (ScheduleDayOfWeek.Sunday, "Неділя")
    ];

    public static ObservableCollection<WorkerScheduleEditorItem> CreateScheduleDays() =>
        new(WeekDays.Select(day => new WorkerScheduleEditorItem(day.Day, day.Name)));

    public static void LoadSchedule(
        ObservableCollection<WorkerScheduleEditorItem> target,
        IEnumerable<WorkerSchedules> schedules)
    {
        var scheduleByDay = schedules.ToDictionary(schedule => schedule.DayOfWeek);
        foreach (var day in target)
        {
            if (scheduleByDay.TryGetValue(day.DayOfWeek, out var schedule))
            {
                day.IsWorking = true;
                day.StartTime = schedule.StartTime.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
                day.EndTime = schedule.EndTime.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
            }
            else
            {
                day.IsWorking = false;
                day.StartTime = "09:00";
                day.EndTime = "18:00";
            }
        }
    }

    public static bool TryGetScheduleEntries(
     IEnumerable<WorkerScheduleEditorItem> days,
     out IReadOnlyList<WorkerScheduleInput> entries,
     out string? errorMessage)
    {
        var schedules = new List<WorkerScheduleInput>();

        foreach (var day in days.Where(day => day.IsWorking))
        {

            if (!day.TryValidateTimes(out var validationError) ||
                !TimeOnly.TryParseExact(day.StartTime, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var startTime) ||
                !TimeOnly.TryParseExact(day.EndTime, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var endTime))
            {
                entries = [];
                errorMessage = $"Введіть час для дня \"{day.DayName}\" ({validationError ?? "некоректне значення"}).";
                return false;
            }

            if (endTime <= startTime)
            {
                entries = [];
                errorMessage = $"Час завершення для дня \"{day.DayName}\" має бути пізніше часу початку.";
                return false;
            }

            schedules.Add(new WorkerScheduleInput(day.DayOfWeek, startTime.ToTimeSpan(), endTime.ToTimeSpan()));
        }

        if (schedules.Count == 0)
        {
            entries = [];
            errorMessage = "Оберіть хоча б один робочий день.";
            return false;
        }

        entries = schedules;
        errorMessage = null;
        return true;
    }
}
