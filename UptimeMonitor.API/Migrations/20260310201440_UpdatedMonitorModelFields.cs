using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UptimeMonitor.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedMonitorModelFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Monitors",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "IntervalSeconds",
                table: "Monitors",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Port",
                table: "Monitors",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Monitors",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Target",
                table: "Monitors",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "TimeoutSeconds",
                table: "Monitors",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "Monitors",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Monitors",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Monitors");

            migrationBuilder.DropColumn(
                name: "IntervalSeconds",
                table: "Monitors");

            migrationBuilder.DropColumn(
                name: "Port",
                table: "Monitors");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Monitors");

            migrationBuilder.DropColumn(
                name: "Target",
                table: "Monitors");

            migrationBuilder.DropColumn(
                name: "TimeoutSeconds",
                table: "Monitors");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Monitors");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Monitors");
        }
    }
}
