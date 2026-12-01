using DevicePolling.Worker.Domain;

namespace DevicePolling.Worker.Messaging;

/// <summary>A request to poll one device. Produced elsewhere; consumed by the worker.</summary>
public sealed record DevicePollMessage(Guid DeviceId, Manufacturer Manufacturer);
