using DevicePolling.Worker.Domain;

namespace DevicePolling.Worker.Connectors;
// factory interface, rest of the application only depends on this interface, not the concrete implementation
public interface IConnectorFactory
{
    IDeviceConnector GetConnector(Manufacturer manufacturer);
}

/// <summary>
/// Resolves the connector for a manufacturer.
/// All connectors are injected through the constructor, so the factory never asks the
/// service provider for anything (no service locator), and its dependencies are visible and testable.
/// Adding a manufacturer = add an enum value + a connector class + one DI registration.
/// </summary>
public sealed class ConnectorFactory : IConnectorFactory
{
    private readonly IReadOnlyDictionary<Manufacturer, IDeviceConnector> _connectors;

    public ConnectorFactory(IEnumerable<IDeviceConnector> connectors)
    {
        // ToDictionary throws at startup if two connectors claim the same manufacturer (fail fast).
        _connectors = connectors.ToDictionary(c => c.Manufacturer);
    }

    public IDeviceConnector GetConnector(Manufacturer manufacturer) =>
        _connectors.TryGetValue(manufacturer, out var connector)
            ? connector
            : throw new NotSupportedException($"No connector is registered for manufacturer '{manufacturer}'.");
}
