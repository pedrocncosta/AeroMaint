using AeroMaint.Application.Abstractions.Repositories;
using AeroMaint.Domain.Entities;

namespace AeroMaint.Application.Commands.MaintenanceOrders.CreateMaintenanceOrder;

    public class CreateMaintenanceOrderCommandHandler
    {
    private readonly IMaintenanceOrderRepository _maintenanceOrderRepository;

    public CreateMaintenanceOrderCommandHandler(IMaintenanceOrderRepository maintenanceOrderRepository)
    {
        _maintenanceOrderRepository = maintenanceOrderRepository;
    }

    public async Task<Guid> HandleAsync(
            CreateMaintenanceOrderCommand command,
            CancellationToken cancellationToken)
    {
        var maintenanceOrder = new MaintenanceOrder(
            command.Title,
            command.Description,
            command.AircraftId,
            command.Priority);

        await _maintenanceOrderRepository.AddAsync(maintenanceOrder, cancellationToken);
        return maintenanceOrder.Id;
    }

}

