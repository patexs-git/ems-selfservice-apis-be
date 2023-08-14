using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updaterequestpendingcodefortransferprocess : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1284dedf-a353-4bd0-b339-8a85dd7c8e43"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "المدير الثاني (المستقبلي)", "Second Manager (Future)" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("20fb31c9-8f90-4906-903c-54d4a5e9e516"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "المدير الثاني (الحالي)", "Second Manager (Current)" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5c9439e3-0731-42c9-809d-9a06ab4a39c7"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير عام الإدارة الحالية", "GM of Current Department" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7ca77705-1a78-4cc5-b642-b2a64134262b"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير عام الإدارة المنتقل إليها", "GM of Future Department" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e87a4ef2-f141-4db9-925d-32d8f838a2df"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "المدير الثاني (الحالي)", "Second Manager (Current)" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f675e760-cf8f-4404-ae52-aa181032a79e"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "المدير المباشر المستقبلي", "Future Line Manager" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1284dedf-a353-4bd0-b339-8a85dd7c8e43"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "2 المدير المباشر المستقبلي", "Future Line Manager 2" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("20fb31c9-8f90-4906-903c-54d4a5e9e516"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "المدير الثاني3 (الحالي)", "Second Manager 3 (Current)" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5c9439e3-0731-42c9-809d-9a06ab4a39c7"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "المدير الثاني2 (الحالي)", "Second Manager 2 (Current)" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7ca77705-1a78-4cc5-b642-b2a64134262b"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "1 المدير المباشر المستقبلي", "Future Line Manager 1" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e87a4ef2-f141-4db9-925d-32d8f838a2df"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "المدير الثاني1  (الحالي)", "Second Manager 1 (Current)" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f675e760-cf8f-4404-ae52-aa181032a79e"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "3 المدير المباشر المستقبلي", "Future Line Manager 3" });
        }
    }
}
