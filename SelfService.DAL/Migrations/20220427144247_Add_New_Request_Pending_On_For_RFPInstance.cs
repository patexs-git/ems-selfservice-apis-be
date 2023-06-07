using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class Add_New_Request_Pending_On_For_RFPInstance : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("00d66e8f-7deb-4dfc-a182-e00dc6a7ba94"), "الموافق", "Approver", "Approver" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("0a603e5a-3c04-4905-9eeb-a2005ab2183a"), "متطلب الشراء", "Assigned PR Initiator", "PRInitiator" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("62568522-5e35-49dd-b5a2-6743f1b694ea"), "موظف التحصيل", "Procurement Employee", "Procurement" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("00d66e8f-7deb-4dfc-a182-e00dc6a7ba94"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0a603e5a-3c04-4905-9eeb-a2005ab2183a"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("62568522-5e35-49dd-b5a2-6743f1b694ea"));
        }
    }
}
