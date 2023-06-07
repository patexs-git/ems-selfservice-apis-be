using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdatePendingOnCode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("48996643-1d33-4849-8501-f2ac63d8eca0"),
                column: "PendingOnCode",
                value: "DirectorOfWorkforceDesignAndPlanning");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("48996643-1d33-4849-8501-f2ac63d8eca0"),
                column: "PendingOnCode",
                value: "DirectorWorkforceDesignPlanning");
        }
    }
}
