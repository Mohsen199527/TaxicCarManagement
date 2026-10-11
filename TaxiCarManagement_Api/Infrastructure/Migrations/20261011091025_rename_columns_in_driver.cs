using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaxiCarManagement_Api.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class rename_columns_in_driver : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ApprovedBy",
                table: "Drivers",
                newName: "ReviewBy");

            migrationBuilder.RenameColumn(
                name: "ApprovedAt",
                table: "Drivers",
                newName: "ReviewAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReviewBy",
                table: "Drivers",
                newName: "ApprovedBy");

            migrationBuilder.RenameColumn(
                name: "ReviewAt",
                table: "Drivers",
                newName: "ApprovedAt");
        }
    }
}
