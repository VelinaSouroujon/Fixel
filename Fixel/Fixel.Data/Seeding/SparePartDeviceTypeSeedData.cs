using Fixel.Data.Models;

using static Fixel.Data.Seeding.DeviceTypeSeedData;
using static Fixel.Data.Seeding.SparePartSeedData;

namespace Fixel.Data.Seeding
{
    public static class SparePartDeviceTypeSeedData
    {
        public static IReadOnlyList<SparePartDeviceType> SparePartDeviceTypes { get; } = new List<SparePartDeviceType>
        {
            new SparePartDeviceType { SparePartId = Iphone15Screen, DeviceTypeId = Phone },
            new SparePartDeviceType { SparePartId = Iphone14Screen, DeviceTypeId = Phone },
            new SparePartDeviceType { SparePartId = Iphone15Battery, DeviceTypeId = Phone },
            new SparePartDeviceType { SparePartId = GalaxyS23Screen, DeviceTypeId = Phone },

            new SparePartDeviceType { SparePartId = UsbCPort, DeviceTypeId = Phone },
            new SparePartDeviceType { SparePartId = UsbCPort, DeviceTypeId = Tablet },
            new SparePartDeviceType { SparePartId = UsbCPort, DeviceTypeId = Laptop },
            new SparePartDeviceType { SparePartId = UsbCPort, DeviceTypeId = ConsoleDevice },

            new SparePartDeviceType { SparePartId = NvmeSsd1Tb, DeviceTypeId = Laptop },
            new SparePartDeviceType { SparePartId = NvmeSsd1Tb, DeviceTypeId = Desktop },
            new SparePartDeviceType { SparePartId = NvmeSsd1Tb, DeviceTypeId = ConsoleDevice },

            new SparePartDeviceType { SparePartId = SataSsd512Gb, DeviceTypeId = Laptop },
            new SparePartDeviceType { SparePartId = SataSsd512Gb, DeviceTypeId = Desktop },

            new SparePartDeviceType { SparePartId = Ddr5Sodimm16Gb, DeviceTypeId = Laptop },
            new SparePartDeviceType { SparePartId = Ddr4Udimm16Gb, DeviceTypeId = Desktop },
            new SparePartDeviceType { SparePartId = LaptopCoolingFan, DeviceTypeId = Laptop },

            new SparePartDeviceType { SparePartId = ThermalPaste, DeviceTypeId = Laptop },
            new SparePartDeviceType { SparePartId = ThermalPaste, DeviceTypeId = Desktop },
            new SparePartDeviceType { SparePartId = ThermalPaste, DeviceTypeId = ConsoleDevice },

            new SparePartDeviceType { SparePartId = Hdmi21Port, DeviceTypeId = ConsoleDevice },
            new SparePartDeviceType { SparePartId = Hdmi21Port, DeviceTypeId = Desktop },
            new SparePartDeviceType { SparePartId = Hdmi21Port, DeviceTypeId = Laptop },

            new SparePartDeviceType { SparePartId = SwitchAnalogStick, DeviceTypeId = ConsoleDevice },
            new SparePartDeviceType { SparePartId = TabletBattery, DeviceTypeId = Tablet },
            new SparePartDeviceType { SparePartId = AtxPowerSupply650W, DeviceTypeId = Desktop },
            new SparePartDeviceType { SparePartId = Ps4ProFanKit, DeviceTypeId = ConsoleDevice }
        }.AsReadOnly();
    }
}