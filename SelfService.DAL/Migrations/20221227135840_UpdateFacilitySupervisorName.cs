using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateFacilitySupervisorName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("09e9b6f5-d613-474c-a68b-af3d0955b087"),
                column: "Name",
                value: "Reject Grievance");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("799f0f04-9945-4f63-a43f-feb2dfca6663"),
                column: "Name",
                value: "Accept Settlement and close");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("db0fe1e8-1bb0-4a85-81c3-09022700b797"),
                column: "NameAr",
                value: "مشرف المرافق");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("09e9b6f5-d613-474c-a68b-af3d0955b087"),
                column: "Name",
                value: "Reject");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("799f0f04-9945-4f63-a43f-feb2dfca6663"),
                column: "Name",
                value: "Complete");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("db0fe1e8-1bb0-4a85-81c3-09022700b797"),
                column: "NameAr",
                value: "مشرف المنشأة");
        }
    }
}
