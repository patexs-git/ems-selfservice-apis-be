using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class pendingoncode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("475ba07f-fdfc-48e0-9c7c-2ead74da52a1"),
                column: "NameAr",
                value: "مدير اكتشاف التهديدات");

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("65dda871-e7f2-4f4d-ab7a-c6679e068c8f"), "إدارة المالية", "Accounting", "AccountingTeam" },
                    { new Guid("ac271f2e-1a00-4e6c-b8d4-b677f1b87bd5"), "إدارة المواهب", "Talent Management", "TalentManagement" },
                    { new Guid("453b9020-f301-46b3-a924-f531f7ab4d8d"), "إدارة التقنية", "IT Clearance group", "SecurityParallel" },
                    { new Guid("b8fcad6b-a7d0-4760-933d-10bac1c7ee13"), "إدارة التقنية", "IT Clearance group", "AssetMngmntParallel" },
                    { new Guid("9a9d5e21-e72b-484f-8ca3-0642f82e6d83"), "إدارة التقنية", "IT Clearance group", "NetworkParallel" },
                    { new Guid("4d378670-051f-4d07-b5d0-92554aa16374"), "التأمين الطبي", "Health Insurance", "HealthInsurance" },
                    { new Guid("132de68d-3d4d-4f5a-a39e-359f49ff353a"), "التأمينات الاجتماعية", "Gosi", "Gosi" },
                    { new Guid("dd1a53ee-5053-458e-a631-6b5326783a58"), "فريق نهاية الخدمة", "End service time", "EndServiceTime" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("132de68d-3d4d-4f5a-a39e-359f49ff353a"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("453b9020-f301-46b3-a924-f531f7ab4d8d"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4d378670-051f-4d07-b5d0-92554aa16374"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("65dda871-e7f2-4f4d-ab7a-c6679e068c8f"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("9a9d5e21-e72b-484f-8ca3-0642f82e6d83"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ac271f2e-1a00-4e6c-b8d4-b677f1b87bd5"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b8fcad6b-a7d0-4760-933d-10bac1c7ee13"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("dd1a53ee-5053-458e-a631-6b5326783a58"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("475ba07f-fdfc-48e0-9c7c-2ead74da52a1"),
                column: "NameAr",
                value: "مدير استخبارات التهديد");
        }
    }
}
