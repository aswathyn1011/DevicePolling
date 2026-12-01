using DevicePolling.Worker.Connectors;
using DevicePolling.Worker.Domain;

namespace DevicePolling.Worker.Polling;

/// <summary>
/// Reads whatever the connector supports. Capabilities are discovered with pattern matching
/// ("is IBatteryLevelReader"), so an unsupported capability is simply left null instead of throwing.
/// </summary>
public sealed class DeviceStateReader
{
    public async Task<DeviceSnapshot> ReadAsync(
        IDeviceConnector connector, Guid deviceId, CancellationToken cancellationToken)
    {
        int? battery = connector is IBatteryLevelReader batteryReader
            ? await batteryReader.GetBatteryPercentageAsync(deviceId, cancellationToken)
            : null;

        double? power = connector is IPowerReader powerReader
            ? await powerReader.GetPowerDrawWattsAsync(deviceId, cancellationToken)
            : null;

        bool? online = connector is IOnlineStatusReader statusReader
            ? await statusReader.IsOnlineAsync(deviceId, cancellationToken)
            : null;

        return new DeviceSnapshot(battery, power, online);
    }
}
