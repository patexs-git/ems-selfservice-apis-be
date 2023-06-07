using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddRemoteSecurityGroupSeed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("312d66da-45b5-4631-bf4d-dcc7ceb8aa30"), "مدير العمليات الأمنية", "Security Operations Director", "SecurityOperationsDirector" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("fb42bddd-823e-44f1-a58c-53f00d480346"), "مجموعة الأمان عن بعد", "Remote Security Group", "RemoteSecurityGroup" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("312d66da-45b5-4631-bf4d-dcc7ceb8aa30"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("fb42bddd-823e-44f1-a58c-53f00d480346"));
        }
    }
}
