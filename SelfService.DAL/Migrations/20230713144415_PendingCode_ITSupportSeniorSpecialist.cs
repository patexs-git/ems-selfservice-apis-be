using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class PendingCode_ITSupportSeniorSpecialist : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("1a1009e1-9ef1-4582-846e-a92a74d62c5d"), " أخصائي دعم الفني لتقنية المعلومات أول", "IT Support Senior Specialist", "ITSupportSeniorSpecialist" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1a1009e1-9ef1-4582-846e-a92a74d62c5d"));
        }
    }
}
