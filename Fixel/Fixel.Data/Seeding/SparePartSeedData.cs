using Fixel.Data.Models;

namespace Fixel.Data.Seeding
{
    public static class SparePartSeedData
    {
        public const int Iphone15Screen = 1;
        public const int Iphone14Screen = 2;
        public const int Iphone15Battery = 3;
        public const int GalaxyS23Screen = 4;
        public const int UsbCPort = 5;
        public const int NvmeSsd1Tb = 6;
        public const int SataSsd512Gb = 7;
        public const int Ddr5Sodimm16Gb = 8;
        public const int Ddr4Udimm16Gb = 9;
        public const int LaptopCoolingFan = 10;
        public const int ThermalPaste = 11;
        public const int Hdmi21Port = 12;
        public const int SwitchAnalogStick = 13;
        public const int TabletBattery = 14;
        public const int AtxPowerSupply650W = 15;
        public const int Ps4ProFanKit = 16;

        public static IReadOnlyList<SparePart> SpareParts { get; } = new List<SparePart>
        {
            new SparePart
            {
                Id = Iphone15Screen,
                StockCode = "PRT-SCR-IP15",
                Name = "iPhone 15 OLED Display Assembly",
                Description = "OEM-grade replacement OLED screen with digitizer and frame.",
                PurchaseCost = 78.00m,
                SellingPrice = 135.00m,
                Quantity = 6,
                ReorderLevel = 3,
                Discontinued = false
            },
            new SparePart
            {
                Id = Iphone14Screen,
                StockCode = "PRT-SCR-IP14",
                Name = "iPhone 14 OLED Display Assembly",
                Description = "Replacement OLED display panel with pre-installed ear speaker mesh.",
                PurchaseCost = 62.00m,
                SellingPrice = 110.00m,
                Quantity = 2,
                ReorderLevel = 3,
                Discontinued = false
            },
            new SparePart
            {
                Id = Iphone15Battery,
                StockCode = "PRT-BAT-IP15",
                Name = "iPhone 15 Replacement Battery",
                Description = "Zero-cycle lithium-ion battery with adhesive strips.",
                PurchaseCost = 16.50m,
                SellingPrice = 38.00m,
                Quantity = 12,
                ReorderLevel = 4,
                Discontinued = false
            },
            new SparePart
            {
                Id = GalaxyS23Screen,
                StockCode = "PRT-SCR-S23",
                Name = "Samsung Galaxy S23 AMOLED Screen",
                Description = "Service pack AMOLED display assembly with mid-frame.",
                PurchaseCost = 85.00m,
                SellingPrice = 145.00m,
                Quantity = 0,
                ReorderLevel = 2,
                Discontinued = false
            },
            new SparePart
            {
                Id = UsbCPort,
                StockCode = "PRT-PRT-USBC",
                Name = "Universal USB-C Charging Port",
                Description = "24-pin surface-mount USB-C receptacle for board-level replacement.",
                PurchaseCost = 4.20m,
                SellingPrice = 15.00m,
                Quantity = 25,
                ReorderLevel = 10,
                Discontinued = false
            },
            new SparePart
            {
                Id = NvmeSsd1Tb,
                StockCode = "PRT-SSD-NVME1T",
                Name = "1TB M.2 NVMe PCIe 4.0 SSD",
                Description = "2280 form factor NVMe solid-state drive.",
                PurchaseCost = 54.00m,
                SellingPrice = 95.00m,
                Quantity = 5,
                ReorderLevel = 3,
                Discontinued = false
            },
            new SparePart
            {
                Id = SataSsd512Gb,
                StockCode = "PRT-SSD-SATA512",
                Name = "512GB 2.5-inch SATA SSD",
                Description = null,
                PurchaseCost = 26.00m,
                SellingPrice = 52.00m,
                Quantity = 8,
                ReorderLevel = 3,
                Discontinued = false
            },
            new SparePart
            {
                Id = Ddr5Sodimm16Gb,
                StockCode = "PRT-RAM-DDR516",
                Name = "16GB DDR5 SO-DIMM 5600MHz",
                Description = "Single 16GB notebook memory module.",
                PurchaseCost = 38.00m,
                SellingPrice = 68.00m,
                Quantity = 4,
                ReorderLevel = 2,
                Discontinued = false
            },
            new SparePart
            {
                Id = Ddr4Udimm16Gb,
                StockCode = "PRT-RAM-DDR416",
                Name = "16GB DDR4 UDIMM 3200MHz",
                Description = null,
                PurchaseCost = 28.00m,
                SellingPrice = 55.00m,
                Quantity = 6,
                ReorderLevel = 2,
                Discontinued = false
            },
            new SparePart
            {
                Id = LaptopCoolingFan,
                StockCode = "PRT-FAN-LAP01",
                Name = "Laptop CPU Cooling Fan Assembly",
                Description = "5V 4-pin replacement blower fan for 14-inch and 15-inch laptops.",
                PurchaseCost = 14.00m,
                SellingPrice = 32.00m,
                Quantity = 2,
                ReorderLevel = 3,
                Discontinued = false
            },
            new SparePart
            {
                Id = ThermalPaste,
                StockCode = "PRT-THM-PASTE",
                Name = "High-Conductivity Thermal Paste (4g)",
                Description = "Non-conductive silicone-free compound for CPU and GPU re-pasting.",
                PurchaseCost = 4.50m,
                SellingPrice = 12.00m,
                Quantity = 14,
                ReorderLevel = 5,
                Discontinued = false
            },
            new SparePart
            {
                Id = Hdmi21Port,
                StockCode = "PRT-PRT-HDMI21",
                Name = "HDMI 2.1 Port Replacement",
                Description = "Reinforced PCB-mount HDMI 2.1 connector.",
                PurchaseCost = 5.50m,
                SellingPrice = 18.00m,
                Quantity = 9,
                ReorderLevel = 4,
                Discontinued = false
            },
            new SparePart
            {
                Id = SwitchAnalogStick,
                StockCode = "PRT-JOY-SW",
                Name = "Nintendo Switch Joy-Con Analog Stick",
                Description = "Hall-effect replacement thumbstick module for left or right Joy-Con.",
                PurchaseCost = 6.00m,
                SellingPrice = 19.00m,
                Quantity = 11,
                ReorderLevel = 4,
                Discontinued = false
            },
            new SparePart
            {
                Id = TabletBattery,
                StockCode = "PRT-BAT-TAB75",
                Name = "Tablet Li-Po Battery (7500mAh)",
                Description = "Replacement internal lithium-polymer pack for 10-inch and 11-inch tablets.",
                PurchaseCost = 19.00m,
                SellingPrice = 42.00m,
                Quantity = 3,
                ReorderLevel = 3,
                Discontinued = false
            },
            new SparePart
            {
                Id = AtxPowerSupply650W,
                StockCode = "PRT-PSU-650W",
                Name = "650W 80+ Bronze ATX Power Supply",
                Description = "Semi-modular standard ATX desktop power supply unit.",
                PurchaseCost = 44.00m,
                SellingPrice = 79.00m,
                Quantity = 3,
                ReorderLevel = 2,
                Discontinued = false
            },
            new SparePart
            {
                Id = Ps4ProFanKit,
                StockCode = "PRT-KIT-PS4P",
                Name = "PlayStation 4 Pro Cooling Fan Kit",
                Description = "Legacy internal fan and thermal pad set; no longer restocked.",
                PurchaseCost = 12.00m,
                SellingPrice = 28.00m,
                Quantity = 1,
                ReorderLevel = 2,
                Discontinued = true
            }
        }.AsReadOnly();
    }
}