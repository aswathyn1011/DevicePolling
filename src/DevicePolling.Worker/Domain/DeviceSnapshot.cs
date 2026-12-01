namespace DevicePolling.Worker.Domain;

/// <summary>A point-in-time reading. Null = capability not supported by the device.</summary>
public sealed record DeviceSnapshot(int? BatteryPercentage, double? PowerDrawWatts, bool? IsOnline);
