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
    [Fact]
    public void NewController_HasNoDevices()
    {
        Assert.Equal(0, controller.DeviceCount);
    }
    [Fact]
    public void RemoveDevice_EmptyController_ReturnsFalse()
    {
        Assert.False(controller.RemoveDevice(1));
    }
    [Fact]
    public void TurnOn_EmptyController_ReturnsFalse()
    {
        Assert.False(controller.TurnOn(1));
    }
    [Fact]
    public void TurnAllOn_EmptyController_DoesNothing()
    {
        controller.TurnAllOn(); // if this throws, the test fails
        Assert.Equal(0, controller.DeviceCount);
    }
    [Fact]
    public void AddDevice_DuplicateId_Throws()
    {
        controller.AddDevice(new SmartDevice(1, "Lamp", true));
        ArgumentException ex = Assert.Throws<ArgumentException>(
        () => controller.AddDevice(new SmartDevice(1, "Another lamp", false)));
        Assert.Equal("A device with ID 1 already exists.", ex.Message);
        Assert.Equal(1, controller.DeviceCount);
    }
    [Fact]
    public void AddDevice_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => controller.AddDevice(null!));
    }
    // A helper, not a test: adds devices with the IDs 1 to count (all off)
    private List<SmartDevice> AddDevices(int count)
    {
        List<SmartDevice> added = new List<SmartDevice>();
        for (int id = 1; id <= count; id++)
        {
            SmartDevice device = new SmartDevice(id, "Device " + id, false);
            controller.AddDevice(device);
            added.Add(device);
        }
        return added;
    }
    [Fact]
    public void RemoveDevice_FirstDevice_LeavesTheOthers()
    {
        AddDevices(3);
        bool removed = controller.RemoveDevice(1);
        Assert.True(removed);
        Assert.Equal(2, controller.DeviceCount);
        Assert.False(controller.HasDevice(1));
        Assert.True(controller.HasDevice(2));
        Assert.True(controller.HasDevice(3));
    }
    [Fact]
    public void RemoveDevice_LastDevice_LeavesTheOthers()
    {
        AddDevices(3);
        bool removed = controller.RemoveDevice(3);
        Assert.True(removed);
        Assert.Equal(2, controller.DeviceCount);
        Assert.True(controller.HasDevice(1));
        Assert.True(controller.HasDevice(2));
        Assert.False(controller.HasDevice(3));
    }
    [Theory]
    [InlineData(1)] // the first device
    [InlineData(5)] // the last device
    public void TurnOn_FirstAndLastDevice_SwitchesOnlyThatDevice(int id)
    {
        List<SmartDevice> devices = AddDevices(5);
        controller.TurnOn(id);
        for (int i = 0; i < devices.Count; i++)
        {
            bool shouldBeOn = (devices[i].DeviceID == id);
            Assert.Equal(shouldBeOn, devices[i].Status);
        }
    }
    [Fact]
    public void AddDevice_LargestPossibleId_CanBeFound()
    {
        controller.AddDevice(new SmartDevice(int.MaxValue, "Lamp", true));
        Assert.True(controller.HasDevice(int.MaxValue));
    }
    [Fact]
    public void AddDevice_ThousandDevices_AllCanBeFound()
    {
        AddDevices(1000);
        Assert.Equal(1000, controller.DeviceCount);
        Assert.True(controller.HasDevice(1));
        Assert.True(controller.HasDevice(1000));
    }
    [Fact]
    public void TurnOff_AfterAnotherDeviceWasRemoved_StillSwitchesTheRightDevice()
    {
        // IDs are not positions in the list: guard against mixing them up
        SmartDevice first = new SmartDevice(1, "First", true);
        SmartDevice second = new SmartDevice(2, "Second", true);
        SmartDevice third = new SmartDevice(3, "Third", true);
        controller.AddDevice(first);
        controller.AddDevice(second);
        controller.AddDevice(third);
        controller.RemoveDevice(2);
        controller.TurnOff(3);
        Assert.False(third.Status);
        Assert.True(first.Status);
    }
}