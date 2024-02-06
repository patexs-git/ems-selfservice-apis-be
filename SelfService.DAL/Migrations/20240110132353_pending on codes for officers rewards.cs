using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class pendingoncodesforofficersrewards : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("bddb5fa8-3d6b-484c-a787-e757dd224c8f"), "الشؤون الأمنية", "Security Affairs", "SecurityAffairs" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("75960604-ce2a-4ced-8df0-2f4cf271b612"), "العمليات – التحصيل", "Collection Operation", "CollectionOperation" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("8d61e61b-4178-42c1-8ef1-4e91fa7505ab"), "نائب الشؤون الأمنية", "Deputy Security Affairs", "DeputySecurityAffairsEmpty" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("75960604-ce2a-4ced-8df0-2f4cf271b612"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8d61e61b-4178-42c1-8ef1-4e91fa7505ab"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("bddb5fa8-3d6b-484c-a787-e757dd224c8f"));
        }
    }
}
