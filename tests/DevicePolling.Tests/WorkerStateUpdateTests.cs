using DevicePolling.Worker.Connectors;
using DevicePolling.Worker.Domain;
using DevicePolling.Worker.Messaging;
using DevicePolling.Worker.Persistence;
using DevicePolling.Worker.Polling;
using Microsoft.EntityFrameworkCore;

namespace DevicePolling.Tests;

public class WorkerStateUpdateTests
{
    [Fact]
    public async Task RepeatedPolls_ForSameDevice_UpdateOneRecord()
    {
        var dbFactory = TestDb.CreateFactory();
        var processor = new DevicePollProcessor(
            new ConnectorFactory(new IDeviceConnector[] { new FakePowerConnector() }),
            new DeviceStateReader(),
            new EfDeviceStateRepository(dbFactory),
            TimeProvider.System);

        var deviceId = Guid.NewGuid();
        var message = new DevicePollMessage(deviceId, Manufacturer.AcmeSolar);

        await processor.ProcessAsync(message, CancellationToken.None); // power = 1000
        await processor.ProcessAsync(message, CancellationToken.None); // power = 1500

        await using var db = await dbFactory.CreateDbContextAsync();
        var rows = await db.DeviceStates.Where(s => s.DeviceId == deviceId).ToListAsync();

        var row = Assert.Single(rows);
        Assert.Equal(1500, row.PowerDrawWatts);
    }
}
