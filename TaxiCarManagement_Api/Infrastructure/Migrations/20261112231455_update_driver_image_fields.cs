using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaxiCarManagement_Api.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class update_driver_image_fields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DriverImagePath",
                table: "Drivers");

            migrationBuilder.AddColumn<string>(
                name: "Avatar_Image",
                table: "Drivers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FailureReason",
                table: "Drivers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageProcessingStatus",
                table: "Drivers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Profile_Image",
                table: "Drivers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Avatar_Image",
                table: "Drivers");

            migrationBuilder.DropColumn(
                name: "FailureReason",
                table: "Drivers");

            migrationBuilder.DropColumn(
                name: "ImageProcessingStatus",
                table: "Drivers");

            migrationBuilder.DropColumn(
                name: "Profile_Image",
                table: "Drivers");

            migrationBuilder.AddColumn<string>(
                name: "DriverImagePath",
                table: "Drivers",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}
