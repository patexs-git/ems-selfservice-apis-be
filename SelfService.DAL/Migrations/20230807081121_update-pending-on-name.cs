using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatependingonname : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("462de367-7d74-476e-be39-eefe282f4879"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "إدارة الاتصالات الإدارية", "Documentation & Administration Department" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("462de367-7d74-476e-be39-eefe282f4879"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "قسم التوثيق", "Documentation Department" });
        }
    }
}
