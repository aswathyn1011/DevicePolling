using DevicePolling.Worker.Domain;
using Microsoft.EntityFrameworkCore;

namespace DevicePolling.Worker.Persistence;

public class DeviceDbContext : DbContext
{
    public DeviceDbContext(DbContextOptions<DeviceDbContext> options) : base(options)
    {
    }

    // The DbSet is the table of device states. Each row is a device, and the primary key is the device's GUID. 
    public DbSet<DeviceState> DeviceStates => Set<DeviceState>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // DeviceId is the primary key: the database itself guarantees one row per device.
        modelBuilder.Entity<DeviceState>().HasKey(s => s.DeviceId);
    }
}
