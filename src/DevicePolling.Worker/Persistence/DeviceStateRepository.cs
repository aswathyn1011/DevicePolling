using DevicePolling.Worker.Domain;
using Microsoft.EntityFrameworkCore;

namespace DevicePolling.Worker.Persistence;

public interface IDeviceStateRepository
{
    Task UpsertAsync(
        Guid deviceId,
        Manufacturer manufacturer,
        DeviceSnapshot snapshot,
        DateTimeOffset polledAt,
        CancellationToken cancellationToken);
}

/// <summary>
/// Upsert = update the device's row if it exists, insert it if it doesn't.
/// Uses IDbContextFactory so each call gets its own short-lived DbContext:
/// the worker is a long-lived singleton, but a DbContext should not be shared or kept alive.
/// </summary>
public sealed class EfDeviceStateRepository : IDeviceStateRepository
{
    private readonly IDbContextFactory<DeviceDbContext> _contextFactory;

    public EfDeviceStateRepository(IDbContextFactory<DeviceDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task UpsertAsync(
        Guid deviceId,
        Manufacturer manufacturer,
        DeviceSnapshot snapshot,
        DateTimeOffset polledAt,
        CancellationToken cancellationToken)
    {
        await using var db = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var state = await db.DeviceStates.FindAsync(new object[] { deviceId }, cancellationToken);
        if (state is null)
        {
            state = new DeviceState { DeviceId = deviceId };
            db.DeviceStates.Add(state);
        }

        state.Manufacturer = manufacturer;
        state.BatteryPercentage = snapshot.BatteryPercentage;
        state.PowerDrawWatts = snapshot.PowerDrawWatts;
        state.IsOnline = snapshot.IsOnline;
        state.LastPolledAt = polledAt;

        await db.SaveChangesAsync(cancellationToken);
    }
}
