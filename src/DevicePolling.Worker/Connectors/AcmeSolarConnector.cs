using DevicePolling.Worker.Domain;

namespace DevicePolling.Worker.Connectors;

/// <summary>
/// Stub for a solar inverter manufacturer: reports power and online status.
/// No battery and no on/off switching, so it does not implement those interfaces.
/// </summary>
public sealed class AcmeSolarConnector : IDeviceConnector, IPowerReader, IOnlineStatusReader
{
    public Manufacturer Manufacturer => Manufacturer.AcmeSolar;

    public async Task<double> GetPowerDrawWattsAsync(Guid deviceId, CancellationToken cancellationToken)
    {
        await SimulateNetworkAsync(cancellationToken);
        return Math.Round(Random.Shared.NextDouble() * 5000, 1);
    }

    public async Task<bool> IsOnlineAsync(Guid deviceId, CancellationToken cancellationToken)
    {
        await SimulateNetworkAsync(cancellationToken);
        return Random.Shared.NextDouble() > 0.1;
    }

    private static Task SimulateNetworkAsync(CancellationToken cancellationToken) =>
        Task.Delay(Random.Shared.Next(10, 100), cancellationToken);
}
