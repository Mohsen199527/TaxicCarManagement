using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaxiCarManagement_Api.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class update_driver_schema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Balance",
                table: "Drivers",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastTransaction",
                table: "Drivers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<decimal>(
                name: "OpeningBalance",
                table: "Drivers",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Balance",
                table: "Drivers");

            migrationBuilder.DropColumn(
                name: "LastTransaction",
                table: "Drivers");

            migrationBuilder.DropColumn(
                name: "OpeningBalance",
                table: "Drivers");
        }
    }
}
