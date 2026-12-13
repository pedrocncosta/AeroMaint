using AeroMaint.Application.Commands.MaintenanceOrders.CreateMaintenanceOrder;
using AeroMaint.Application.Queries.MaintenanceOrders.GetMaintenanceOrder;
using Microsoft.AspNetCore.Mvc;

namespace AeroMaint.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class MaintenanceOrderController : ControllerBase
{
    private readonly CreateMaintenanceOrderCommandHandler _createHandler;
    private readonly GetMaintenanceOrderByIdQueryHandler _getHandler;

    public MaintenanceOrderController(
        CreateMaintenanceOrderCommandHandler createHandl, GetMaintenanceOrderByIdQueryHandler getHandler
        )
    {
        _createHandler = createHandl;
        _getHandler = getHandler;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateMaintenanceOrderCommand command,
        CancellationToken cancellationToken)
    {
        var maintenanceOrderId = await _createHandler.HandleAsync(
            command,
            cancellationToken);

        return Ok(maintenanceOrderId);
    }

    [HttpGet]
    public async Task<IActionResult> Get(Guid Id, CancellationToken cancellationToken)
    {
        var maintenanceOrder = await _getHandler.HandleAsync(
            new GetMaintenanceOrderByIdQuery(Id),
            cancellationToken);

        if (maintenanceOrder == null)
        {
            return NotFound();
        }

        return Ok(maintenanceOrder);
    }
}

