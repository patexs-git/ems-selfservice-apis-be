using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddPendingOnCodesForAccessService : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("36b17ee6-b98c-4589-b017-71f5df88634f"), "صاحب العمل", "Business Owner", "BusinessOwner" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("4e743868-1c91-416f-a2d1-a40ec21f2337"), "مدير مالك التطبيق", "Application Owner Manager", "ApplicationOwnerManager" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("021aa5fa-5da4-4068-9750-bbea1adad156"), "فريق إدارة الوصول إلى الهوية", "Identity Access Management Team", "IdentityAccMngmtTeam" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("021aa5fa-5da4-4068-9750-bbea1adad156"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("36b17ee6-b98c-4589-b017-71f5df88634f"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4e743868-1c91-416f-a2d1-a40ec21f2337"));
        }
    }
}
