using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddRequestPendingOn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("ba789f3a-5080-4563-a578-ad6567083932"), "الدعم الفني بالجمارك", "Custom Operations", "CustomOperations" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("1860119e-9e2e-4fec-b941-c7118b4a4021"), "الدعم الفني لأمن المعلومات", "Security Operations", "SecurityOperations" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("8e59352e-6ddd-46cd-95fd-729542016eec"), "الدعم الفني", "IT Helpdesk", "RemedyTeam" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1860119e-9e2e-4fec-b941-c7118b4a4021"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8e59352e-6ddd-46cd-95fd-729542016eec"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ba789f3a-5080-4563-a578-ad6567083932"));
        }
    }
}
