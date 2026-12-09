
using AeroMaint.Application.Commands.Aircraft;
using AeroMaint.Application.Commands.Aircraft.Handlers;
using AeroMaint.Application.Queries.Aircraft;
using AeroMaint.Application.Queries.Aircraft.Handlers;
using Microsoft.AspNetCore.Mvc;
using AeroMaint.Api.Contracts.Aircraft;

namespace AeroMaint.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AircraftController : ControllerBase
{
    private readonly CreateAircraftCommandHandler _handler;
    private readonly GetAircraftByIdQueryHandler _getHandler;
    private readonly UpdateAircraftModelCommandHandler _updateHandler;


    public AircraftController(
        CreateAircraftCommandHandler handler,
        GetAircraftByIdQueryHandler getHandler,
        UpdateAircraftModelCommandHandler updateHandler)
    {
        _handler = handler;
        _getHandler = getHandler;
        _updateHandler = updateHandler;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateAircraftCommand command,
        CancellationToken cancellationToken)
    {
        var aircraftId = await _handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(aircraftId);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(
    Guid id,
    CancellationToken cancellationToken)
    {
        var aircraft = await _getHandler.HandleAsync(
            new GetAircraftByIdQuery(id),
            cancellationToken);

        if (aircraft is null)
        {
            return NotFound();
        }

        var response = new AircraftResponse(
            aircraft.Id,
            aircraft.Registration,
            aircraft.Manufacturer,
            aircraft.Model,
            aircraft.Status);

        return Ok(response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateModel(
    Guid id,
    UpdateAircraftModelCommand command,
    CancellationToken cancellationToken)
    {
        if (id != command.AircraftId)
        {
            return BadRequest();
        }

        await _updateHandler.HandleAsync(
            command,
            cancellationToken);

        return NoContent();
    }
}
