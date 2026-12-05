using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Fixel.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "SpareParts",
                columns: new[] { "Id", "Description", "Discontinued", "Name", "PurchaseCost", "Quantity", "ReorderLevel", "SellingPrice", "StockCode" },
                values: new object[,]
                {
                    { 1, "OEM-grade replacement OLED screen with digitizer and frame.", false, "iPhone 15 OLED Display Assembly", 78.00m, 6, 3, 135.00m, "PRT-SCR-IP15" },
                    { 2, "Replacement OLED display panel with pre-installed ear speaker mesh.", false, "iPhone 14 OLED Display Assembly", 62.00m, 2, 3, 110.00m, "PRT-SCR-IP14" },
                    { 3, "Zero-cycle lithium-ion battery with adhesive strips.", false, "iPhone 15 Replacement Battery", 16.50m, 12, 4, 38.00m, "PRT-BAT-IP15" },
                    { 4, "Service pack AMOLED display assembly with mid-frame.", false, "Samsung Galaxy S23 AMOLED Screen", 85.00m, 0, 2, 145.00m, "PRT-SCR-S23" },
                    { 5, "24-pin surface-mount USB-C receptacle for board-level replacement.", false, "Universal USB-C Charging Port", 4.20m, 25, 10, 15.00m, "PRT-PRT-USBC" },
                    { 6, "2280 form factor NVMe solid-state drive.", false, "1TB M.2 NVMe PCIe 4.0 SSD", 54.00m, 5, 3, 95.00m, "PRT-SSD-NVME1T" },
                    { 7, null, false, "512GB 2.5-inch SATA SSD", 26.00m, 8, 3, 52.00m, "PRT-SSD-SATA512" },
                    { 8, "Single 16GB notebook memory module.", false, "16GB DDR5 SO-DIMM 5600MHz", 38.00m, 4, 2, 68.00m, "PRT-RAM-DDR516" },
                    { 9, null, false, "16GB DDR4 UDIMM 3200MHz", 28.00m, 6, 2, 55.00m, "PRT-RAM-DDR416" },
                    { 10, "5V 4-pin replacement blower fan for 14-inch and 15-inch laptops.", false, "Laptop CPU Cooling Fan Assembly", 14.00m, 2, 3, 32.00m, "PRT-FAN-LAP01" },
                    { 11, "Non-conductive silicone-free compound for CPU and GPU re-pasting.", false, "High-Conductivity Thermal Paste (4g)", 4.50m, 14, 5, 12.00m, "PRT-THM-PASTE" },
                    { 12, "Reinforced PCB-mount HDMI 2.1 connector.", false, "HDMI 2.1 Port Replacement", 5.50m, 9, 4, 18.00m, "PRT-PRT-HDMI21" },
                    { 13, "Hall-effect replacement thumbstick module for left or right Joy-Con.", false, "Nintendo Switch Joy-Con Analog Stick", 6.00m, 11, 4, 19.00m, "PRT-JOY-SW" },
                    { 14, "Replacement internal lithium-polymer pack for 10-inch and 11-inch tablets.", false, "Tablet Li-Po Battery (7500mAh)", 19.00m, 3, 3, 42.00m, "PRT-BAT-TAB75" },
                    { 15, "Semi-modular standard ATX desktop power supply unit.", false, "650W 80+ Bronze ATX Power Supply", 44.00m, 3, 2, 79.00m, "PRT-PSU-650W" },
                    { 16, "Legacy internal fan and thermal pad set; no longer restocked.", true, "PlayStation 4 Pro Cooling Fan Kit", 12.00m, 1, 2, 28.00m, "PRT-KIT-PS4P" }
                });

            migrationBuilder.InsertData(
                table: "Technicians",
                columns: new[] { "Id", "Email", "FirstName", "IsActive", "LastName", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "marco.conti@fixel.example.com", "Marco", true, "Conti", "+44 7700 900201" },
                    { 2, "hannah.lind@fixel.example.com", "Hannah", true, "Lind", "+44 7700 900202" },
                    { 3, "tariq.almansoor@fixel.example.com", "Tariq", true, "Al-Mansoor", "+44 7700 900203" },
                    { 4, "klara.novak@fixel.example.com", "Klara", true, "Novak", "+44 7700 900204" },
                    { 5, "owen.gallagher@fixel.example.com", "Owen", false, "Gallagher", "+44 7700 900205" }
                });

            migrationBuilder.InsertData(
                table: "SparePartDeviceTypes",
                columns: new[] { "DeviceTypeId", "SparePartId" },
                values: new object[,]
                {
                    { 1, 5 },
                    { 1, 6 },
                    { 1, 7 },
                    { 1, 8 },
                    { 1, 10 },
                    { 1, 11 },
                    { 1, 12 },
                    { 2, 6 },
                    { 2, 7 },
                    { 2, 9 },
                    { 2, 11 },
                    { 2, 12 },
                    { 2, 15 },
                    { 3, 1 },
                    { 3, 2 },
                    { 3, 3 },
                    { 3, 4 },
                    { 3, 5 },
                    { 4, 5 },
                    { 4, 14 },
                    { 5, 5 },
                    { 5, 6 },
                    { 5, 11 },
                    { 5, 12 },
                    { 5, 13 },
                    { 5, 16 }
                });

            migrationBuilder.InsertData(
                table: "TechnicianSpecialties",
                columns: new[] { "DeviceTypeId", "TechnicianId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 4 },
                    { 1, 5 },
                    { 2, 1 },
                    { 2, 4 },
                    { 2, 5 },
                    { 3, 2 },
                    { 3, 3 },
                    { 3, 4 },
                    { 4, 2 },
                    { 4, 3 },
                    { 4, 4 },
                    { 5, 3 },
                    { 5, 4 },
                    { 6, 4 },
                    { 6, 5 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 1, 5 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 1, 6 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 1, 7 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 1, 8 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 1, 10 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 1, 11 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 1, 12 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 2, 6 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 2, 7 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 2, 9 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 2, 11 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 2, 12 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 2, 15 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 3, 3 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 3, 4 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 3, 5 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 4, 5 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 4, 14 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 5, 5 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 5, 6 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 5, 11 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 5, 12 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 5, 13 });

            migrationBuilder.DeleteData(
                table: "SparePartDeviceTypes",
                keyColumns: new[] { "DeviceTypeId", "SparePartId" },
                keyValues: new object[] { 5, 16 });

            migrationBuilder.DeleteData(
                table: "TechnicianSpecialties",
                keyColumns: new[] { "DeviceTypeId", "TechnicianId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "TechnicianSpecialties",
                keyColumns: new[] { "DeviceTypeId", "TechnicianId" },
                keyValues: new object[] { 1, 4 });

            migrationBuilder.DeleteData(
                table: "TechnicianSpecialties",
                keyColumns: new[] { "DeviceTypeId", "TechnicianId" },
                keyValues: new object[] { 1, 5 });

            migrationBuilder.DeleteData(
                table: "TechnicianSpecialties",
                keyColumns: new[] { "DeviceTypeId", "TechnicianId" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "TechnicianSpecialties",
                keyColumns: new[] { "DeviceTypeId", "TechnicianId" },
                keyValues: new object[] { 2, 4 });

            migrationBuilder.DeleteData(
                table: "TechnicianSpecialties",
                keyColumns: new[] { "DeviceTypeId", "TechnicianId" },
                keyValues: new object[] { 2, 5 });

            migrationBuilder.DeleteData(
                table: "TechnicianSpecialties",
                keyColumns: new[] { "DeviceTypeId", "TechnicianId" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "TechnicianSpecialties",
                keyColumns: new[] { "DeviceTypeId", "TechnicianId" },
                keyValues: new object[] { 3, 3 });

            migrationBuilder.DeleteData(
                table: "TechnicianSpecialties",
                keyColumns: new[] { "DeviceTypeId", "TechnicianId" },
                keyValues: new object[] { 3, 4 });

            migrationBuilder.DeleteData(
                table: "TechnicianSpecialties",
                keyColumns: new[] { "DeviceTypeId", "TechnicianId" },
                keyValues: new object[] { 4, 2 });

            migrationBuilder.DeleteData(
                table: "TechnicianSpecialties",
                keyColumns: new[] { "DeviceTypeId", "TechnicianId" },
                keyValues: new object[] { 4, 3 });

            migrationBuilder.DeleteData(
                table: "TechnicianSpecialties",
                keyColumns: new[] { "DeviceTypeId", "TechnicianId" },
                keyValues: new object[] { 4, 4 });

            migrationBuilder.DeleteData(
                table: "TechnicianSpecialties",
                keyColumns: new[] { "DeviceTypeId", "TechnicianId" },
                keyValues: new object[] { 5, 3 });

            migrationBuilder.DeleteData(
                table: "TechnicianSpecialties",
                keyColumns: new[] { "DeviceTypeId", "TechnicianId" },
                keyValues: new object[] { 5, 4 });

            migrationBuilder.DeleteData(
                table: "TechnicianSpecialties",
                keyColumns: new[] { "DeviceTypeId", "TechnicianId" },
                keyValues: new object[] { 6, 4 });

            migrationBuilder.DeleteData(
                table: "TechnicianSpecialties",
                keyColumns: new[] { "DeviceTypeId", "TechnicianId" },
                keyValues: new object[] { 6, 5 });

            migrationBuilder.DeleteData(
                table: "SpareParts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "SpareParts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "SpareParts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "SpareParts",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "SpareParts",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "SpareParts",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "SpareParts",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "SpareParts",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "SpareParts",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "SpareParts",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "SpareParts",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "SpareParts",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "SpareParts",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "SpareParts",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "SpareParts",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "SpareParts",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Technicians",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Technicians",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Technicians",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Technicians",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Technicians",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
