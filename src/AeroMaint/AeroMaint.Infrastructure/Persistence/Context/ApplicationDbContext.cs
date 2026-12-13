using Microsoft.EntityFrameworkCore;
using AeroMaint.Domain.Entities;

namespace AeroMaint.Infrastructure.Persistence.Context
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Aircraft> Aircrafts => Set<Aircraft>();
        public DbSet<MaintenanceOrder> MaintenanceOrders { get; set; }

    }
}
