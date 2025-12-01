using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DBContext.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Devices",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    DeviceName = table.Column<string>(type: "text", nullable: false),
                    DeviceType = table.Column<string>(type: "character varying(21)", maxLength: 21, nullable: false),
                    DatabaseName = table.Column<string>(type: "text", nullable: false),
                    AirInsideDevice_DeviceID = table.Column<string>(type: "text", nullable: true),
                    AirInsideDevice_Topic = table.Column<string>(type: "text", nullable: true),
                    DeviceID = table.Column<string>(type: "text", nullable: true),
                    Topic = table.Column<string>(type: "text", nullable: true),
                    EnergyDevice_DeviceID = table.Column<string>(type: "text", nullable: true),
                    EnergyDevice_Topic = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Devices", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Devices_AirInsideDevice_DeviceID",
                table: "Devices",
                column: "AirInsideDevice_DeviceID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Devices_DeviceID",
                table: "Devices",
                column: "DeviceID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Devices_EnergyDevice_DeviceID",
                table: "Devices",
                column: "EnergyDevice_DeviceID",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Devices");
        }
    }
}
