using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addNetworksPoolpendingon : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("f130ce50-9d3c-4478-a737-0084d88f22d9"), "مجموعة الشبكات", "Networks Pool", "NetworksPool" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("89ac8eca-28fb-468c-a7a1-6fb84ffc3578"), "مجموعة عمليات الأنظمة وقواعد البيانات", "Systems And Database Operations Pool", "SystemsAndDatabaseOpsPool" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("89ac8eca-28fb-468c-a7a1-6fb84ffc3578"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f130ce50-9d3c-4478-a737-0084d88f22d9"));
        }
    }
}
