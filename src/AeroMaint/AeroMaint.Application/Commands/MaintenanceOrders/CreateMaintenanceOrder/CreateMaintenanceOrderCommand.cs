using AeroMaint.Domain.Enums;

namespace AeroMaint.Application.Commands.MaintenanceOrders.CreateMaintenanceOrder;

public record CreateMaintenanceOrderCommand
(
    string Title,
    string Description,
    Guid AircraftId,
    Priority Priority
);

