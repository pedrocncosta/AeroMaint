using AeroMaint.Domain.Entities;

namespace AeroMaint.Application.Abstractions.Repositories;

public interface IAircraftRepository
{
    Task AddAsync(
        Aircraft aircraft,
        CancellationToken cancellationToken);

    Task<Aircraft?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    Task UpdateAsync(
    Aircraft aircraft,
    CancellationToken cancellationToken);
}