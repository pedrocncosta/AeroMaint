using AeroMaint.Application.Abstractions.Repositories;
using AeroMaint.Domain.Entities;
using AeroMaint.Infrastructure.Persistence.Context;

namespace AeroMaint.Infrastructure.Persistence.Repositories;

public class AircraftRepository
    : IAircraftRepository
{
    private readonly ApplicationDbContext _context;
    public AircraftRepository(
    ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        Aircraft aircraft,
        CancellationToken cancellationToken)
    {
        await _context.Aircrafts.AddAsync(
    aircraft,
    cancellationToken);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task<Aircraft?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _context.Aircrafts.FindAsync(
                [id],
                cancellationToken);
    }

    public async Task UpdateAsync(
    Aircraft aircraft,
    CancellationToken cancellationToken)
    {
        _context.Aircrafts.Update(aircraft);

        await _context.SaveChangesAsync(
            cancellationToken);
    }
}