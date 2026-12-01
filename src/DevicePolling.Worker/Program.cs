using System.Threading.Channels;
using DevicePolling.Worker.Connectors;
using DevicePolling.Worker.Messaging;
using DevicePolling.Worker.Persistence;
using DevicePolling.Worker.Polling;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

// In-memory queue. Bounded, so a fast producer waits instead of filling memory (backpressure).
var channel = Channel.CreateBounded<DevicePollMessage>(new BoundedChannelOptions(capacity: 100)
{
    FullMode = BoundedChannelFullMode.Wait,
    SingleReader = true
});
builder.Services.AddSingleton(channel.Reader);
builder.Services.AddSingleton(channel.Writer);

// Connectors: each registered as IDeviceConnector; the factory receives them all.
builder.Services.AddSingleton<IDeviceConnector, AcmeSolarConnector>();
builder.Services.AddSingleton<IDeviceConnector, VoltEVConnector>();
builder.Services.AddSingleton<IConnectorFactory, ConnectorFactory>();

// Persistence: EF Core in-memory database, one short-lived DbContext per operation.
builder.Services.AddDbContextFactory<DeviceDbContext>(options => options.UseInMemoryDatabase("DeviceStates"));
builder.Services.AddSingleton<IDeviceStateRepository, EfDeviceStateRepository>();

// Polling pipeline.
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<DeviceStateReader>();
builder.Services.AddSingleton<DevicePollProcessor>();

builder.Services.AddHostedService<SampleMessageProducer>();
builder.Services.AddHostedService<DevicePollingWorker>();

await builder.Build().RunAsync();