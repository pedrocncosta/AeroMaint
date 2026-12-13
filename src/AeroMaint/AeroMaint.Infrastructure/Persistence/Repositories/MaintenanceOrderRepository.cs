using AeroMaint.Application.Abstractions.Repositories;
using AeroMaint.Domain.Entities;
using AeroMaint.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace AeroMaint.Infrastructure.Persistence.Repositories;

public class MaintenanceOrderRepository : IMaintenanceOrderRepository
{
    private readonly ApplicationDbContext _context;

    public MaintenanceOrderRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        MaintenanceOrder maintenanceOrder,
        CancellationToken cancellationToken)
    {
        await _context.MaintenanceOrders.AddAsync(
            maintenanceOrder,
            cancellationToken);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task<MaintenanceOrder?> GetByIdAsync(
       Guid id,
       CancellationToken cancellationToken)
    {
        return await _context.MaintenanceOrders
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public async Task UpdateAsync(
        MaintenanceOrder maintenanceOrder,
        CancellationToken cancellationToken)
    {
        _context.MaintenanceOrders.Update(
            maintenanceOrder);

        await _context.SaveChangesAsync(
            cancellationToken);
    }
}


