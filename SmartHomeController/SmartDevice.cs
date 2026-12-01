using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHomeController
{
    public class SmartDevice
    {
        // private fields
        private int deviceID;
        private string deviceName;
        private bool status;

        // public properties
        public int DeviceID
        {
            get { return deviceID; }
            set
            {
                if (value < 1)
                {
                    throw new ArgumentException("A device ID must be 1 or more.");
                }
                deviceID = value;
            }
        }
        public string DeviceName
        {
            get { return deviceName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length > 30)
                {
                    throw new ArgumentException("A device name must be 1 to 30 characters long.");
                }
                deviceName = value;
            }
        }

        public bool Status
        {
            get { return status; }
            set {  status = value; }
        }

        // Parameterised constructor
        public SmartDevice(int smartDeviceID, string smartDeviceName, bool smartDeviceStatus)
        {
            DeviceID = smartDeviceID;
            DeviceName = smartDeviceName;
            Status = smartDeviceStatus;
        }

        // Methods
        public void TurnOn()
        {
            Status = true;
        }

        // virtual: a subclass is ALLOWED to replace this method
        public virtual void TurnOff()
        {
            Status = false;
        }


        public virtual void GetStatus()
        {
            Console.WriteLine($"Device ID: {DeviceID}, Name: {DeviceName}, Status: {(Status ? "ON" : "OFF")}");
        }
    }
}
