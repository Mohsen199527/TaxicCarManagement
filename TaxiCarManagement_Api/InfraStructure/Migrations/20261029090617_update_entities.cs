using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaxiCarManagement_Api.InfraStructure.Migrations
{
    /// <inheritdoc />
    public partial class update_entities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DriverIds",
                table: "TaxiCars");

            migrationBuilder.DropColumn(
                name: "EngineNumber",
                table: "TaxiCars");

            migrationBuilder.DropColumn(
                name: "LastTaxiLicenseDate",
                table: "TaxiCars");

            migrationBuilder.DropColumn(
                name: "OldOwners",
                table: "TaxiCars");

            migrationBuilder.DropColumn(
                name: "TaxiLicenseIds",
                table: "TaxiCars");

            migrationBuilder.RenameColumn(
                name: "TaxiCarIds",
                table: "Drivers",
                newName: "SharedTaxiCarIds");

            migrationBuilder.RenameColumn(
                name: "Year",
                table: "Cars",
                newName: "ReleaseYear");

            migrationBuilder.RenameColumn(
                name: "Brand",
                table: "Cars",
                newName: "Company");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "TechnicalInspection",
                table: "TaxiCars",
                type: "Date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "InsuranceExpireDate",
                table: "TaxiCars",
                type: "Date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "OwnerTaxiCarIds",
                table: "Drivers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OwnerTaxiCarIds",
                table: "Drivers");

            migrationBuilder.RenameColumn(
                name: "SharedTaxiCarIds",
                table: "Drivers",
                newName: "TaxiCarIds");

            migrationBuilder.RenameColumn(
                name: "ReleaseYear",
                table: "Cars",
                newName: "Year");

            migrationBuilder.RenameColumn(
                name: "Company",
                table: "Cars",
                newName: "Brand");

            migrationBuilder.AlterColumn<DateTime>(
                name: "TechnicalInspection",
                table: "TaxiCars",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "Date");

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsuranceExpireDate",
                table: "TaxiCars",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "Date");

            migrationBuilder.AddColumn<string>(
                name: "DriverIds",
                table: "TaxiCars",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EngineNumber",
                table: "TaxiCars",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastTaxiLicenseDate",
                table: "TaxiCars",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OldOwners",
                table: "TaxiCars",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TaxiLicenseIds",
                table: "TaxiCars",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
