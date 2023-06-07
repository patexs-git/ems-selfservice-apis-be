using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class SENDBACK_1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("ec2cd983-befd-4436-8186-d8ee0e48aa07"),
                columns: new[] { "LabelAr", "LabelEn", "Name" },
                values: new object[] { "إعادة الطلب", "Send Back", "Send Back" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("ec2cd983-befd-4436-8186-d8ee0e48aa07"),
                columns: new[] { "LabelAr", "LabelEn", "Name" },
                values: new object[] { "مزيد من الملاحظات", "Update Policy", "Update Policy" });
        }
    }
}
