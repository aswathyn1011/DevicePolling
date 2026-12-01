using System.Threading.Channels;
using DevicePolling.Worker.Connectors;
using DevicePolling.Worker.Domain;
using DevicePolling.Worker.Messaging;
using DevicePolling.Worker.Persistence;
using DevicePolling.Worker.Polling;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace DevicePolling.Tests;

public class WorkerResilienceTests
{
    [Fact]
    public async Task ConnectorFailure_DoesNotStopWorker_FromProcessingOtherMessages()
    {
        var dbFactory = TestDb.CreateFactory();
        var processor = new DevicePollProcessor(
            new ConnectorFactory(new IDeviceConnector[]
            {
                new FakePowerConnector(Manufacturer.AcmeSolar),
                new FailingConnector(Manufacturer.VoltEV)
            }),
            new DeviceStateReader(),
            new EfDeviceStateRepository(dbFactory),
            TimeProvider.System);

        var channel = Channel.CreateUnbounded<DevicePollMessage>();
        var failingDevice = Guid.NewGuid();
        var healthyDevice = Guid.NewGuid();
        await channel.Writer.WriteAsync(new DevicePollMessage(failingDevice, Manufacturer.VoltEV));
        await channel.Writer.WriteAsync(new DevicePollMessage(healthyDevice, Manufacturer.AcmeSolar));
        channel.Writer.Complete();

        var lifetime = new FakeLifetime();
        var worker = new DevicePollingWorker(
            channel.Reader, processor, lifetime, NullLogger<DevicePollingWorker>.Instance);

        await worker.StartAsync(CancellationToken.None);
        await worker.ExecuteTask!; // completes once the channel is drained

        await using var db = await dbFactory.CreateDbContextAsync();
        Assert.True(await db.DeviceStates.AnyAsync(s => s.DeviceId == healthyDevice));
        Assert.False(await db.DeviceStates.AnyAsync(s => s.DeviceId == failingDevice));
        Assert.True(lifetime.StopRequested);
    }
}
