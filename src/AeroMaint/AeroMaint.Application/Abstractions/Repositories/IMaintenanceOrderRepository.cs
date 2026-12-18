using AeroMaint.Domain.Entities;

namespace AeroMaint.Application.Abstractions.Repositories;

    public interface IMaintenanceOrderRepository
    {
    Task AddAsync(
        MaintenanceOrder maintenanceOrder,
        CancellationToken cancellationToken);

    Task<MaintenanceOrder?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        MaintenanceOrder maintenanceOrder,
        CancellationToken cancellationToken);
}

