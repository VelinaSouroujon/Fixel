using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fixel.Data.Migrations
{
    /// <inheritdoc />
    public partial class ExpandRepairTicket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SparePartDeviceTypes_DeviceTypes_DeviceTypeId",
                table: "SparePartDeviceTypes");

            migrationBuilder.AddColumn<int>(
                name: "AssignedTechnicianId",
                table: "RepairTickets",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DeviceCollections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CollectedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RepairTicketId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceCollections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeviceCollections_RepairTickets_RepairTicketId",
                        column: x => x.RepairTicketId,
                        principalTable: "RepairTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DiagnosticFees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    FeeType = table.Column<int>(type: "int", nullable: false),
                    RepairTicketId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiagnosticFees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DiagnosticFees_RepairTickets_RepairTicketId",
                        column: x => x.RepairTicketId,
                        principalTable: "RepairTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RepairTicketId = table.Column<int>(type: "int", nullable: false),
                    PaymentMethod = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DateTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_RepairTickets_RepairTicketId",
                        column: x => x.RepairTicketId,
                        principalTable: "RepairTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pricing",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PricingType = table.Column<int>(type: "int", nullable: false),
                    RepairTicketId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pricing", x => x.Id);
                    table.UniqueConstraint("AK_Pricing_Id_PricingType", x => new { x.Id, x.PricingType });
                    table.ForeignKey(
                        name: "FK_Pricing_RepairTickets_RepairTicketId",
                        column: x => x.RepairTicketId,
                        principalTable: "RepairTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RepairTicketSpareParts",
                columns: table => new
                {
                    RepairTicketId = table.Column<int>(type: "int", nullable: false),
                    SparePartId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsTakenFromStock = table.Column<bool>(type: "bit", nullable: false),
                    Disposition = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RepairTicketSpareParts", x => new { x.RepairTicketId, x.SparePartId });
                    table.ForeignKey(
                        name: "FK_RepairTicketSpareParts_RepairTickets_RepairTicketId",
                        column: x => x.RepairTicketId,
                        principalTable: "RepairTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RepairTicketSpareParts_SpareParts_SparePartId",
                        column: x => x.SparePartId,
                        principalTable: "SpareParts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StatusHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RepairTicketId = table.Column<int>(type: "int", nullable: false),
                    PreviousStatus = table.Column<int>(type: "int", nullable: false),
                    NewStatus = table.Column<int>(type: "int", nullable: false),
                    QuotedAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    DateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EntryType = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatusHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StatusHistories_RepairTickets_RepairTicketId",
                        column: x => x.RepairTicketId,
                        principalTable: "RepairTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RepairTicketId = table.Column<int>(type: "int", nullable: false),
                    Success = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DateTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tests_RepairTickets_RepairTicketId",
                        column: x => x.RepairTicketId,
                        principalTable: "RepairTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Warranties",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumberOfDays = table.Column<int>(type: "int", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    RepairTicketId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Warranties", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Warranties_RepairTickets_RepairTicketId",
                        column: x => x.RepairTicketId,
                        principalTable: "RepairTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FixedPricing",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    PricingType = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FixedPricing", x => x.Id);
                    table.CheckConstraint("CK_FixedPricing_PricingType", "PricingType = 1");
                    table.ForeignKey(
                        name: "FK_FixedPricing_Pricing_Id_PricingType",
                        columns: x => new { x.Id, x.PricingType },
                        principalTable: "Pricing",
                        principalColumns: new[] { "Id", "PricingType" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HourlyPricing",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    PricingType = table.Column<int>(type: "int", nullable: false),
                    Hours = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Rate = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HourlyPricing", x => x.Id);
                    table.CheckConstraint("CK_HourlyPricing_PricingType", "PricingType = 0");
                    table.ForeignKey(
                        name: "FK_HourlyPricing_Pricing_Id_PricingType",
                        columns: x => new { x.Id, x.PricingType },
                        principalTable: "Pricing",
                        principalColumns: new[] { "Id", "PricingType" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Approvals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApprovalMethod = table.Column<int>(type: "int", nullable: false),
                    ApprovedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StatusHistoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Approvals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Approvals_StatusHistories_StatusHistoryId",
                        column: x => x.StatusHistoryId,
                        principalTable: "StatusHistories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "RepairTickets",
                keyColumn: "Id",
                keyValue: 1,
                column: "AssignedTechnicianId",
                value: null);

            migrationBuilder.UpdateData(
                table: "RepairTickets",
                keyColumn: "Id",
                keyValue: 2,
                column: "AssignedTechnicianId",
                value: null);

            migrationBuilder.UpdateData(
                table: "RepairTickets",
                keyColumn: "Id",
                keyValue: 3,
                column: "AssignedTechnicianId",
                value: null);

            migrationBuilder.UpdateData(
                table: "RepairTickets",
                keyColumn: "Id",
                keyValue: 4,
                column: "AssignedTechnicianId",
                value: null);

            migrationBuilder.UpdateData(
                table: "RepairTickets",
                keyColumn: "Id",
                keyValue: 5,
                column: "AssignedTechnicianId",
                value: null);

            migrationBuilder.UpdateData(
                table: "RepairTickets",
                keyColumn: "Id",
                keyValue: 6,
                column: "AssignedTechnicianId",
                value: null);

            migrationBuilder.UpdateData(
                table: "RepairTickets",
                keyColumn: "Id",
                keyValue: 7,
                column: "AssignedTechnicianId",
                value: null);

            migrationBuilder.UpdateData(
                table: "RepairTickets",
                keyColumn: "Id",
                keyValue: 8,
                column: "AssignedTechnicianId",
                value: null);

            migrationBuilder.UpdateData(
                table: "RepairTickets",
                keyColumn: "Id",
                keyValue: 9,
                column: "AssignedTechnicianId",
                value: null);

            migrationBuilder.UpdateData(
                table: "RepairTickets",
                keyColumn: "Id",
                keyValue: 10,
                column: "AssignedTechnicianId",
                value: null);

            migrationBuilder.UpdateData(
                table: "RepairTickets",
                keyColumn: "Id",
                keyValue: 11,
                column: "AssignedTechnicianId",
                value: null);

            migrationBuilder.UpdateData(
                table: "RepairTickets",
                keyColumn: "Id",
                keyValue: 12,
                column: "AssignedTechnicianId",
                value: null);

            migrationBuilder.UpdateData(
                table: "RepairTickets",
                keyColumn: "Id",
                keyValue: 13,
                column: "AssignedTechnicianId",
                value: null);

            migrationBuilder.UpdateData(
                table: "RepairTickets",
                keyColumn: "Id",
                keyValue: 14,
                column: "AssignedTechnicianId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_RepairTickets_AssignedTechnicianId",
                table: "RepairTickets",
                column: "AssignedTechnicianId");

            migrationBuilder.CreateIndex(
                name: "IX_Approvals_StatusHistoryId",
                table: "Approvals",
                column: "StatusHistoryId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeviceCollections_RepairTicketId",
                table: "DeviceCollections",
                column: "RepairTicketId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DiagnosticFees_RepairTicketId",
                table: "DiagnosticFees",
                column: "RepairTicketId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FixedPricing_Id_PricingType",
                table: "FixedPricing",
                columns: new[] { "Id", "PricingType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HourlyPricing_Id_PricingType",
                table: "HourlyPricing",
                columns: new[] { "Id", "PricingType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_RepairTicketId",
                table: "Payments",
                column: "RepairTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_Pricing_RepairTicketId",
                table: "Pricing",
                column: "RepairTicketId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RepairTicketSpareParts_SparePartId",
                table: "RepairTicketSpareParts",
                column: "SparePartId");

            migrationBuilder.CreateIndex(
                name: "IX_StatusHistories_RepairTicketId",
                table: "StatusHistories",
                column: "RepairTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_Tests_RepairTicketId",
                table: "Tests",
                column: "RepairTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_Warranties_RepairTicketId",
                table: "Warranties",
                column: "RepairTicketId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RepairTickets_Technicians_AssignedTechnicianId",
                table: "RepairTickets",
                column: "AssignedTechnicianId",
                principalTable: "Technicians",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SparePartDeviceTypes_DeviceTypes_DeviceTypeId",
                table: "SparePartDeviceTypes",
                column: "DeviceTypeId",
                principalTable: "DeviceTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RepairTickets_Technicians_AssignedTechnicianId",
                table: "RepairTickets");

            migrationBuilder.DropForeignKey(
                name: "FK_SparePartDeviceTypes_DeviceTypes_DeviceTypeId",
                table: "SparePartDeviceTypes");

            migrationBuilder.DropTable(
                name: "Approvals");

            migrationBuilder.DropTable(
                name: "DeviceCollections");

            migrationBuilder.DropTable(
                name: "DiagnosticFees");

            migrationBuilder.DropTable(
                name: "FixedPricing");

            migrationBuilder.DropTable(
                name: "HourlyPricing");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "RepairTicketSpareParts");

            migrationBuilder.DropTable(
                name: "Tests");

            migrationBuilder.DropTable(
                name: "Warranties");

            migrationBuilder.DropTable(
                name: "StatusHistories");

            migrationBuilder.DropTable(
                name: "Pricing");

            migrationBuilder.DropIndex(
                name: "IX_RepairTickets_AssignedTechnicianId",
                table: "RepairTickets");

            migrationBuilder.DropColumn(
                name: "AssignedTechnicianId",
                table: "RepairTickets");

            migrationBuilder.AddForeignKey(
                name: "FK_SparePartDeviceTypes_DeviceTypes_DeviceTypeId",
                table: "SparePartDeviceTypes",
                column: "DeviceTypeId",
                principalTable: "DeviceTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
