using AeroMaint.Application.Abstractions.Repositories;
using AeroMaint.Domain.Exceptions;

namespace AeroMaint.Application.Commands.Aircraft.Handlers;

public class UpdateAircraftModelCommandHandler
{
    private readonly IAircraftRepository _repository;

    public UpdateAircraftModelCommandHandler(
        IAircraftRepository repository)
    {
        _repository = repository;
    }

    public async Task HandleAsync(
        UpdateAircraftModelCommand command,
        CancellationToken cancellationToken)
    {
        var aircraft = await _repository.GetByIdAsync(
            command.AircraftId,
            cancellationToken);

        if (aircraft is null)
        {
            throw new DomainException(
                "Aircraft not found.");
        }

        aircraft.ChangeModel(command.Model);

        await _repository.UpdateAsync(
            aircraft,
            cancellationToken);
    }
}