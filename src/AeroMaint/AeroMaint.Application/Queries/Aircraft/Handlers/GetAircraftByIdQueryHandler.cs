using AeroMaint.Application.Abstractions.Repositories;
using AircraftEntity = AeroMaint.Domain.Entities.Aircraft;

namespace AeroMaint.Application.Queries.Aircraft.Handlers;

public class GetAircraftByIdQueryHandler
{
    private readonly IAircraftRepository _repository;

    public GetAircraftByIdQueryHandler(
        IAircraftRepository repository)
    {
        _repository = repository;
    }

    public async Task<AircraftEntity?> HandleAsync(
        GetAircraftByIdQuery query,
        CancellationToken cancellationToken)
    {
        return await _repository.GetByIdAsync(
            query.Id,
            cancellationToken);
    }
}