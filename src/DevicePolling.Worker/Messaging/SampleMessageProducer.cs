using System.Threading.Channels;
using DevicePolling.Worker.Domain;

namespace DevicePolling.Worker.Messaging;

/// <summary>
/// Stands in for the real queue: writes a fixed set of poll messages, then completes the channel.
/// Each device is polled several times, to show that repeated polls update the same record.
/// </summary>
public sealed class SampleMessageProducer : BackgroundService
{
    // Fixed IDs (not Guid.NewGuid()) so the same devices are polled every round and every run.
    private static readonly Guid SolarDevice = Guid.Parse("3f8a2c71-9d4e-4b6a-a1f2-7c5e8d0b9a14");
    private static readonly Guid EvDevice = Guid.Parse("b72e4f19-0c3d-4e8b-9a6f-2d1c5e7a8b30");

    private readonly ChannelWriter<DevicePollMessage> _writer;

    public SampleMessageProducer(ChannelWriter<DevicePollMessage> writer)
    {
        _writer = writer;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            for (var round = 0; round < 3; round++)
            {
                await _writer.WriteAsync(new DevicePollMessage(SolarDevice, Manufacturer.AcmeSolar), stoppingToken);
                await _writer.WriteAsync(new DevicePollMessage(EvDevice, Manufacturer.VoltEV), stoppingToken);
            }
        }
        finally
        {
            // Tell the consumer there will be no more messages.
            _writer.TryComplete();
        }
    }
}
