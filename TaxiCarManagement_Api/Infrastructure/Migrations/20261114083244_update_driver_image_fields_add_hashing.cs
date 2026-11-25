using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaxiCarManagement_Api.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class update_driver_image_fields_add_hashing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Hashed_Image",
                table: "Drivers",
                type: "varbinary(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Hashed_Image",
                table: "Drivers");
        }
    }
}
