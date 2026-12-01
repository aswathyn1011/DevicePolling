using DevicePolling.Worker.Domain;

namespace DevicePolling.Worker.Connectors;

// Interface composition: one small interface per capability.
// A connector implements IDeviceConnector plus only the capabilities its devices support.

/// <summary>Every connector: identifies which manufacturer it talks to.</summary>
public interface IDeviceConnector
{
    Manufacturer Manufacturer { get; }
}

public interface IBatteryLevelReader
{
    Task<int> GetBatteryPercentageAsync(Guid deviceId, CancellationToken cancellationToken);
}

public interface IPowerReader
{
    Task<double> GetPowerDrawWattsAsync(Guid deviceId, CancellationToken cancellationToken);
}

public interface IOnlineStatusReader
{
    Task<bool> IsOnlineAsync(Guid deviceId, CancellationToken cancellationToken);
}

public interface ISwitchable
{
    Task SetPowerAsync(Guid deviceId, bool on, CancellationToken cancellationToken);
}
