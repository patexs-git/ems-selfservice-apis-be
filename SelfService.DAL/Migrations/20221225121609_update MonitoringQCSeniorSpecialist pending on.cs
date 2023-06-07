using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updateMonitoringQCSeniorSpecialistpendingon : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d96ec9b1-f526-45f7-8776-e5fab999fef9"),
                column: "NameEn",
                value: "Monitoring and Quality Control Specialist");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d96ec9b1-f526-45f7-8776-e5fab999fef9"),
                column: "NameEn",
                value: "Monitoring and Qualit Control Specialist");
        }
    }
}
