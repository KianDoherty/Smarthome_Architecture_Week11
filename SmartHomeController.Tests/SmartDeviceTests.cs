namespace SmartHomeController.Tests;

public class SmartDeviceTests
{
    [Fact]
    public void Constructor_SetsIdNameAndStatus()
    {
        // Arrange and Act
        SmartDevice device = new SmartDevice(7, "Hall lamp", true);
        // Assert
        Assert.Equal(7, device.DeviceID);
        Assert.Equal("Hall lamp", device.DeviceName);
        Assert.True(device.Status);
    }
    [Fact]
    public void TurnOn_WhenOff_SetsStatusToTrue()
    {
        // Arrange
        SmartDevice device = new SmartDevice(1, "Lamp", false);
        // Act
        device.TurnOn();
        // Assert
        Assert.True(device.Status);
    }
    [Fact]
    public void TurnOff_WhenOn_SetsStatusToFalse()
    {
        SmartDevice device = new SmartDevice(1, "Lamp", true);
        device.TurnOff();
        Assert.False(device.Status);
    }
}
