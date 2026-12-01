using DevicePolling.Worker.Polling;

namespace DevicePolling.Tests;

public class CapabilityHandlingTests
{
    [Fact]
    public async Task ReadAsync_UnsupportedCapabilities_AreNullAndDoNotThrow()
    {
        // FakePowerConnector supports power + online, but has no battery.
        var reader = new DeviceStateReader();

        var snapshot = await reader.ReadAsync(new FakePowerConnector(), Guid.NewGuid(), CancellationToken.None);

        Assert.Null(snapshot.BatteryPercentage);
        Assert.Equal(1000, snapshot.PowerDrawWatts);
        Assert.True(snapshot.IsOnline);
    }
}
