namespace DevicePolling.Worker.Domain;

/// <summary>
/// The current state of one device. There is exactly one row per device (DeviceId is the key);
/// every poll updates this row instead of adding a new one.
/// A null value (?) means the device does not support that capability (or did not report it),
/// which is different from a real value such as 0% battery.
/// </summary>
public class DeviceState
{
    public Guid DeviceId { get; set; }
    public Manufacturer Manufacturer { get; set; }
    public int? BatteryPercentage { get; set; }
    public double? PowerDrawWatts { get; set; }
    public bool? IsOnline { get; set; }
    public DateTimeOffset LastPolledAt { get; set; }
}
