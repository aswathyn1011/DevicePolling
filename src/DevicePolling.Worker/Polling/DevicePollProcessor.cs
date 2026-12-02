using DevicePolling.Worker.Connectors;
using DevicePolling.Worker.Domain;
using DevicePolling.Worker.Messaging;
using DevicePolling.Worker.Persistence;
            
namespace DevicePolling.Worker.Polling;

/// <summary>
/// Handles ONE poll message: resolve connector -> read state -> upsert.
/// Kept separate from the worker loop so the business steps can be unit-tested without a channel.
/// </summary>
public sealed class DevicePollProcessor
{
    private readonly ConnectorFactory _connectorFactory;
    private readonly DeviceStateReader _stateReader;
    private readonly IDeviceStateRepository _repository;
    private readonly TimeProvider _timeProvider;

    public DevicePollProcessor(
        ConnectorFactory connectorFactory,
        DeviceStateReader stateReader,
        IDeviceStateRepository repository,
        TimeProvider timeProvider)
    {
        _connectorFactory = connectorFactory;
        _stateReader = stateReader;
        _repository = repository;
        _timeProvider = timeProvider;
    }

    public async Task<DeviceSnapshot> ProcessAsync(DevicePollMessage message, CancellationToken cancellationToken)
    {
        var connector = _connectorFactory.GetConnector(message.Manufacturer);
        var snapshot = await _stateReader.ReadAsync(connector, message.DeviceId, cancellationToken);

        await _repository.UpsertAsync(
            message.DeviceId,
            message.Manufacturer,
            snapshot,
            _timeProvider.GetUtcNow(),
            cancellationToken);

        return snapshot;
    }
}
