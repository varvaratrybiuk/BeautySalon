using BeautySalon.Errors;
using BeautySalon.Errors.ErrorReasons;
using BeautySalon.Guards;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;

namespace BeautySalon.Services;

public interface ISalonManagementService
{
    Task<Result<IReadOnlyList<Service>>> GetActiveServicesAsync(CancellationToken cancellationToken = default);
    Task<Result<int>> UpdatePricesAsync(decimal percentage, int? serviceId = null, CancellationToken cancellationToken = default);
    Task<Result<ManagerStatisticsData>> GetStatisticsDataAsync(CancellationToken cancellationToken = default);
}

public sealed record ManagerStatisticsData(
    IReadOnlyList<Appointment> Appointments,
    IReadOnlyList<SalonLocation> Locations,
    IReadOnlyList<BeautySalonDB.Models.Customer> Customers);

public sealed class SalonManagementService(
    IServiceRepository serviceRepository,
    ISalonLocationRepository locationRepository,
    ICustomerRepository customerRepository,
    IAppointmentRepository appointmentRepository,
    ISessionGuard sessionGuard) : ISalonManagementService
{
    public async Task<Result<IReadOnlyList<Service>>> GetActiveServicesAsync(CancellationToken cancellationToken = default)
    {
        var manager = sessionGuard.EnsureManager();
        if (!manager.IsSuccess)
            return Result<IReadOnlyList<Service>>.Failure(SalonFailureReason.ManagerRequired);

        return Result<IReadOnlyList<Service>>.Success(await serviceRepository.GetActiveAsync(cancellationToken));
    }

    public async Task<Result<int>> UpdatePricesAsync(decimal percentage, int? serviceId = null, CancellationToken cancellationToken = default)
    {
        var manager = sessionGuard.EnsureManager();
        if (!manager.IsSuccess)
            return Result<int>.Failure(SalonFailureReason.ManagerRequired);

        if (percentage is < -100 or > 100)
            return Result<int>.Failure(SalonFailureReason.InvalidPercentage);

        var trackedServices = await serviceRepository.GetTrackedActiveAsync(cancellationToken);
        var servicesToUpdate = serviceId is null
            ? trackedServices
            : trackedServices.Where(service => service.Id == serviceId.Value).ToArray();
        if (servicesToUpdate.Count == 0)
            return Result<int>.Failure(SalonFailureReason.ServicesNotFound);

        var updatedPrices = servicesToUpdate
            .Select(service => (Service: service, Price: decimal.Round(service.Price * (1 + percentage / 100), 2)))
            .ToArray();
        if (updatedPrices.Any(item => item.Price < 0))
            return Result<int>.Failure(SalonFailureReason.InvalidPrice);

        foreach (var item in updatedPrices)
            item.Service.UpdatePrice(item.Price);

        await serviceRepository.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(servicesToUpdate.Count);
    }

    public async Task<Result<ManagerStatisticsData>> GetStatisticsDataAsync(CancellationToken cancellationToken = default)
    {
        var manager = sessionGuard.EnsureManager();
        if (!manager.IsSuccess)
            return Result<ManagerStatisticsData>.Failure(SalonFailureReason.ManagerRequired);

        var appointments = await appointmentRepository.GetAllForManagerAsync(cancellationToken);
        var locations = await locationRepository.GetActiveAsync(cancellationToken);
        var customers = await customerRepository.GetActiveAsync(cancellationToken);
        return Result<ManagerStatisticsData>.Success(new ManagerStatisticsData(appointments, locations, customers));
    }
}
