using AeroMaint.Application.Abstractions.Repositories;
using AeroMaint.Domain.Entities;

namespace AeroMaint.Application.Queries.MaintenanceOrders.GetMaintenanceOrder;
    public class GetMaintenanceOrderByIdQueryHandler
    {
    private readonly IMaintenanceOrderRepository _repository;

    public GetMaintenanceOrderByIdQueryHandler(IMaintenanceOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<MaintenanceOrder?> HandleAsync(
        GetMaintenanceOrderByIdQuery query,
        CancellationToken cancellationToken)
    {
        return await _repository.GetByIdAsync(
            query.Id,
            cancellationToken);
    }
}

