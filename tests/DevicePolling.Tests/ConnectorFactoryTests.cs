using DevicePolling.Worker.Connectors;
using DevicePolling.Worker.Domain;

namespace DevicePolling.Tests;

public class ConnectorFactoryTests
{
    private readonly ConnectorFactory _factory =
        new(new IDeviceConnector[] { new AcmeSolarConnector(), new VoltEVConnector() });

    [Theory]
    [InlineData(Manufacturer.AcmeSolar, typeof(AcmeSolarConnector))]
    [InlineData(Manufacturer.VoltEV, typeof(VoltEVConnector))]
    public void GetConnector_ReturnsConnectorForManufacturer(Manufacturer manufacturer, Type expectedType)
    {
        var connector = _factory.GetConnector(manufacturer);

        Assert.IsType(expectedType, connector);
    }

    [Fact]
    public void GetConnector_UnknownManufacturer_ThrowsNotSupported()
    {
        Assert.Throws<NotSupportedException>(() => _factory.GetConnector((Manufacturer)999));
    }
}
