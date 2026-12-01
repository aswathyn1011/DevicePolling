using DevicePolling.Worker.Connectors;
using DevicePolling.Worker.Domain;
using DevicePolling.Worker.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DevicePolling.Tests;

/// <summary>Deterministic connector: power + online only, power increases on every call.</summary>
internal sealed class FakePowerConnector : IDeviceConnector, IPowerReader, IOnlineStatusReader
{
    private double _nextPower = 1000;

    public FakePowerConnector(Manufacturer manufacturer = Manufacturer.AcmeSolar) => Manufacturer = manufacturer;

    public Manufacturer Manufacturer { get; }

    public Task<double> GetPowerDrawWattsAsync(Guid deviceId, CancellationToken cancellationToken)
    {
        var power = _nextPower;
        _nextPower += 500;
        return Task.FromResult(power);
    }

    public Task<bool> IsOnlineAsync(Guid deviceId, CancellationToken cancellationToken) => Task.FromResult(true);
}

/// <summary>Connector whose every call fails, like an OEM API that is down.</summary>
internal sealed class FailingConnector : IDeviceConnector, IOnlineStatusReader
{
    public FailingConnector(Manufacturer manufacturer) => Manufacturer = manufacturer;

    public Manufacturer Manufacturer { get; }

    public Task<bool> IsOnlineAsync(Guid deviceId, CancellationToken cancellationToken) =>
        throw new InvalidOperationException("Simulated API failure");
}

/// <summary>Minimal IHostApplicationLifetime so the worker can be run in a test.</summary>
internal sealed class FakeLifetime : IHostApplicationLifetime
{
    public bool StopRequested { get; private set; }
    public CancellationToken ApplicationStarted => CancellationToken.None;
    public CancellationToken ApplicationStopping => CancellationToken.None;
    public CancellationToken ApplicationStopped => CancellationToken.None;
    public void StopApplication() => StopRequested = true;
}

internal static class TestDb
{
    /// <summary>A fresh, isolated in-memory database for each test.</summary>
    public static IDbContextFactory<DeviceDbContext> CreateFactory() =>
        new ServiceCollection()
            .AddDbContextFactory<DeviceDbContext>(o => o.UseInMemoryDatabase(Guid.NewGuid().ToString()))
            .BuildServiceProvider()
            .GetRequiredService<IDbContextFactory<DeviceDbContext>>();
}
