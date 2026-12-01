namespace SmartHomeController.Tests;

public class SmartHomeControllerTests
{
    private readonly SmartHomeController controller;
    // xUnit makes a new object of this class for every test,
    // so every test starts with an empty controller
    public SmartHomeControllerTests()
    {
        controller = new SmartHomeController();
    }
    [Fact]
    public void AddDevice_NewDevice_IncreasesDeviceCount()
    {
        controller.AddDevice(new SmartDevice(1, "Lamp", true));
        Assert.Equal(1, controller.DeviceCount);
    }
    [Fact]
    public void HasDevice_KnownId_ReturnsTrue()
    {
        controller.AddDevice(new SmartDevice(3, "Lamp", true));
        Assert.True(controller.HasDevice(3));
    }
    [Fact]
    public void HasDevice_UnknownId_ReturnsFalse()
    {
        controller.AddDevice(new SmartDevice(3, "Lamp", true));
        Assert.False(controller.HasDevice(99));
    }
    // more tests go here
    [Fact]
    public void RemoveDevice_KnownId_RemovesIt()
    {
        controller.AddDevice(new SmartDevice(1, "Lamp", true));
        bool removed = controller.RemoveDevice(1);
        Assert.True(removed);
        Assert.False(controller.HasDevice(1));
    }
    [Fact]
    public void TurnOn_KnownId_SwitchesOnlyThatDevice()
    {
        SmartDevice first = new SmartDevice(1, "First", false);
        SmartDevice second = new SmartDevice(2, "Second", false);
        controller.AddDevice(first);
        controller.AddDevice(second);
        bool found = controller.TurnOn(2);
        Assert.True(found);
        Assert.False(first.Status);
        Assert.True(second.Status);
    }
    [Fact]
    public void TurnAllOff_EachDeviceTurnsOffInItsOwnWay()
    {
        // One call, a different result for each kind of device: polymorphism
        SmartSpeaker speaker = new SmartSpeaker(30, true, 2, "Kitchen speaker", true);
        SmartSecurityCamera camera =
        new SmartSecurityCamera(4, "Front door camera", true, "1080p", true);
        controller.AddDevice(speaker);
        controller.AddDevice(camera);
        controller.TurnAllOff();
        Assert.False(speaker.IsPlaying);
        Assert.False(camera.RecordingStatus);
    }
}