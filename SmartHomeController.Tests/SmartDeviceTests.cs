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

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TurnOn_FromEitherState_EndsOn(bool startsOn)
    {
        SmartDevice device = new SmartDevice(1, "Lamp", startsOn);
        device.TurnOn();
        Assert.True(device.Status);
    }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TurnOff_FromEitherState_EndsOff(bool startsOn)
    {
        SmartDevice device = new SmartDevice(1, "Lamp", startsOn);
        device.TurnOff();
        Assert.False(device.Status);
    }
    [Theory]
    [InlineData(1)] // the minimum
    [InlineData(500)] // an ordinary value
    [InlineData(int.MaxValue)] // the maximum for an int
    public void Constructor_ValidId_IsAccepted(int id)
    {
        SmartDevice device = new SmartDevice(id, "Lamp", true);
        Assert.Equal(id, device.DeviceID);
    }
    [Theory]
    [InlineData(0)] // just below the minimum
    [InlineData(-1)]
    [InlineData(int.MinValue)] // the minimum for an int
    public void Constructor_IdBelowMinimum_Throws(int id)
    {
        Assert.Throws<ArgumentException>(() => new SmartDevice(id, "Lamp", true));
    }
    [Theory]
    [InlineData(1)] // the minimum
    [InlineData(30)] // the maximum
    public void Constructor_NameLengthInRange_IsAccepted(int length)
    {
        string name = new string('x', length); // 'x' repeated
        SmartDevice device = new SmartDevice(1, name, true);
        Assert.Equal(name, device.DeviceName);
    }
    [Theory]
    [InlineData(0)] // just below the minimum
    [InlineData(31)] // just above the maximum
    public void Constructor_NameLengthOutOfRange_Throws(int length)
    {
        string name = new string('x', length);
        Assert.Throws<ArgumentException>(() => new SmartDevice(1, name, true));
    }
    [Fact]
    public void Constructor_NameOfSpacesOnly_Throws()
    {
        Assert.Throws<ArgumentException>(() => new SmartDevice(1, " ", true));
    }
}
