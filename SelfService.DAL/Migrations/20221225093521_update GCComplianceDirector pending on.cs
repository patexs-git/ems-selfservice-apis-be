using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updateGCComplianceDirectorpendingon : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2cb1e77f-250b-4355-b87b-9c66b6c75298"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير إدارة الحوكمة", "Governance Director" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2cb1e77f-250b-4355-b87b-9c66b6c75298"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مدير الامتثال", "GC Compliance Director" });
        }
    }
}
