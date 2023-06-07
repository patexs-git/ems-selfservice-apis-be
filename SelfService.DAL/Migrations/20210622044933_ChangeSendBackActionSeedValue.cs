using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class ChangeSendBackActionSeedValue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("ec2cd983-befd-4436-8186-d8ee0e48aa07"),
                columns: new[] { "LabelAr", "LabelEn" },
                values: new object[] { "إعادة الطلب", "Send Back" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("ec2cd983-befd-4436-8186-d8ee0e48aa07"),
                columns: new[] { "LabelAr", "LabelEn" },
                values: new object[] { "تم إعادته", "Sent Back" });
        }
    }
}
