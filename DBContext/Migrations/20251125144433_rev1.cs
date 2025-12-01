using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBContext.Migrations
{
    /// <inheritdoc />
    public partial class rev1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Devices_AirInsideDevice_DeviceID",
                table: "Devices");

            migrationBuilder.DropIndex(
                name: "IX_Devices_EnergyDevice_DeviceID",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "AirInsideDevice_DeviceID",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "AirInsideDevice_Topic",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "EnergyDevice_DeviceID",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "EnergyDevice_Topic",
                table: "Devices");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AirInsideDevice_DeviceID",
                table: "Devices",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AirInsideDevice_Topic",
                table: "Devices",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EnergyDevice_DeviceID",
                table: "Devices",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EnergyDevice_Topic",
                table: "Devices",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Devices_AirInsideDevice_DeviceID",
                table: "Devices",
                column: "AirInsideDevice_DeviceID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Devices_EnergyDevice_DeviceID",
                table: "Devices",
                column: "EnergyDevice_DeviceID",
                unique: true);
        }
    }
}
