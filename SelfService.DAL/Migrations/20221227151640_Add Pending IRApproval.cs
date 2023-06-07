using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddPendingIRApproval : Migration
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

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("e18753a2-f170-4f54-813a-b4a41fec54a6"), "معتمد", "IR Approval", "IRApproval" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e18753a2-f170-4f54-813a-b4a41fec54a6"));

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
        }
    }
}
