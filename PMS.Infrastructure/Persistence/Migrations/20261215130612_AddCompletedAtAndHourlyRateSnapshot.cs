using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PMS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCompletedAtAndHourlyRateSnapshot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedAtUtc",
                table: "WorkTasks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "HourlyRateSnapshot",
                table: "TimesheetEntries",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkTasks_CompletedAtUtc",
                table: "WorkTasks",
                column: "CompletedAtUtc");

            migrationBuilder.AddCheckConstraint(
                name: "CK_TimesheetEntries_HourlyRate_NonNegative",
                table: "TimesheetEntries",
                sql: "[HourlyRateSnapshot] IS NULL OR [HourlyRateSnapshot] >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WorkTasks_CompletedAtUtc",
                table: "WorkTasks");

            migrationBuilder.DropCheckConstraint(
                name: "CK_TimesheetEntries_HourlyRate_NonNegative",
                table: "TimesheetEntries");

            migrationBuilder.DropColumn(
                name: "CompletedAtUtc",
                table: "WorkTasks");

            migrationBuilder.DropColumn(
                name: "HourlyRateSnapshot",
                table: "TimesheetEntries");
        }
    }
}
