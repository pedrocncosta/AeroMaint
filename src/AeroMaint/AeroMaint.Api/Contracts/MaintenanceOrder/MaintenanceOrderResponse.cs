using AeroMaint.Domain.Enums;

namespace AeroMaint.Api.Contracts.MaintenanceOrder;    
    public record MaintenanceOrderResponse(
    Guid Id,
    string Title,
    string Description,
    Guid AircraftId,
    Priority Priority,
    MaintenanceStatus Status);
