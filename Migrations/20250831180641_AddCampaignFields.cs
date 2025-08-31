using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MarketingDashboard.Migrations
{
    /// <inheritdoc />
    public partial class AddCampaignFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Campaigns",
                newName: "StartDate");

            migrationBuilder.AddColumn<decimal>(
                name: "Budget",
                table: "Campaigns",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "Conversions",
                table: "Campaigns",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "Campaigns",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Budget",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "Conversions",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "Campaigns");

            migrationBuilder.RenameColumn(
                name: "StartDate",
                table: "Campaigns",
                newName: "CreatedAt");
        }
    }
}
