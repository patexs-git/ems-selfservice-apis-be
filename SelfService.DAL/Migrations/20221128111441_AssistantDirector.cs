using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AssistantDirector : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("6460a3f8-7dba-4a53-bc7e-b28572c79537"), " مدير عام عمليات التشغيل", "IT Operations General Manager", "IToperationDirector" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("6d43b1d3-8504-49d8-8077-0bc2555d6b22"), " مدير إدارة الشبكات", "Infrastructure Asset Management Officers", "NetworkDirector" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("d6d83f40-f3bb-491a-a08e-54e72d3a431d"), "مساعد المدير", "Assistant Director", "AssistantDirector" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6460a3f8-7dba-4a53-bc7e-b28572c79537"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6d43b1d3-8504-49d8-8077-0bc2555d6b22"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d6d83f40-f3bb-491a-a08e-54e72d3a431d"));
        }
    }
}
