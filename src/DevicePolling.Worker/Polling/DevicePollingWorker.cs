using System.Threading.Channels;
using DevicePolling.Worker.Messaging;

namespace DevicePolling.Worker.Polling;

/// <summary>
/// Background worker: reads poll messages from the channel and processes them one by one.
/// A failure for one message is logged and skipped, so one bad device or connector never stops the worker.
/// When the channel is completed (no more messages), the worker stops the application.
/// </summary>
public sealed class DevicePollingWorker : BackgroundService
{
    private readonly ChannelReader<DevicePollMessage> _reader;
    private readonly DevicePollProcessor _processor;
    private readonly IHostApplicationLifetime _lifetime;
    private readonly ILogger<DevicePollingWorker> _logger;

    public DevicePollingWorker(
        ChannelReader<DevicePollMessage> reader,
        DevicePollProcessor processor,
        IHostApplicationLifetime lifetime,
        ILogger<DevicePollingWorker> logger)
    {
        _reader = reader;
        _processor = processor;
        _lifetime = lifetime;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var message in _reader.ReadAllAsync(stoppingToken))
            {
                try
                {
                    var snapshot = await _processor.ProcessAsync(message, stoppingToken);
                    _logger.LogInformation(
                        "Polled {Manufacturer} device {DeviceId}: battery={Battery}, power={Power}W, online={Online}",
                        message.Manufacturer, message.DeviceId,
                        snapshot.BatteryPercentage, snapshot.PowerDrawWatts, snapshot.IsOnline);
                }
                catch (Exception ex) when (ex is not OperationCanceledException || !stoppingToken.IsCancellationRequested)
                {
                    // Isolate failures: log and continue with the next message.
                    // Cancellation caused by shutdown is NOT caught here; it goes to the outer catch.
                    _logger.LogError(ex,
                        "Failed to poll {Manufacturer} device {DeviceId}; continuing with the next message",
                        message.Manufacturer, message.DeviceId);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Shutdown requested (e.g. Ctrl+C), either while processing a message or while
            // waiting for the next one. Not an error, and the host is already stopping.
            _logger.LogWarning("Cancellation requested; stopping the device polling worker.");
            return;
        }

        _logger.LogInformation("No more poll messages; stopping.");
        _lifetime.StopApplication();
    }
}
