using DevicePolling.Worker.Domain;

namespace DevicePolling.Worker.Connectors;

/// <summary>
/// Stub for an EV manufacturer: reports battery and online status, and can be switched (charging on/off).
/// No power reading, so it does not implement IPowerReader.
/// The battery call fails now and then, to simulate a flaky OEM API.
/// </summary>
public sealed class VoltEVConnector : IDeviceConnector, IBatteryLevelReader, IOnlineStatusReader, ISwitchable
{
    public Manufacturer Manufacturer => Manufacturer.VoltEV;

    public async Task<int> GetBatteryPercentageAsync(Guid deviceId, CancellationToken cancellationToken)
    {
        await SimulateNetworkAsync(cancellationToken);

        if (Random.Shared.NextDouble() < 0.15)
        {
            throw new TimeoutException($"VoltEV API timed out for device {deviceId}.");
        }

        return Random.Shared.Next(0, 101);
    }

    public async Task<bool> IsOnlineAsync(Guid deviceId, CancellationToken cancellationToken)
    {
        await SimulateNetworkAsync(cancellationToken);
        return Random.Shared.Next(10) > 0;
    }

    public async Task SetPowerAsync(Guid deviceId, bool on, CancellationToken cancellationToken)
    {
        await SimulateNetworkAsync(cancellationToken);
    }

    private static Task SimulateNetworkAsync(CancellationToken cancellationToken) =>
        Task.Delay(Random.Shared.Next(20, 100), cancellationToken);
}
