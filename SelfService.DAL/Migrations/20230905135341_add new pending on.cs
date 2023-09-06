using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addnewpendingon : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("40281bdc-4ff4-4335-969a-80386ee471f2"), "مدير أنشطة الاتصالات الداخلية", "Internal Communications Activities Director", "CCDirector" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("40281bdc-4ff4-4335-969a-80386ee471f2"));
        }
    }
}
