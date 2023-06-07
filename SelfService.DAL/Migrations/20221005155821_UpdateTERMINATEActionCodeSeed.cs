using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateTERMINATEActionCodeSeed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("bd095181-94f2-40e5-b22c-15bae57c1859"),
                columns: new[] { "ActionTakenLabelAr", "ActionTakenLabelEn", "LabelAr", "LabelEn" },
                values: new object[] { "ارسال الى المحافظ", "Send to The Governor", "إرسال الى المحافظ", "Send to The Governor" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("bd095181-94f2-40e5-b22c-15bae57c1859"),
                columns: new[] { "ActionTakenLabelAr", "ActionTakenLabelEn", "LabelAr", "LabelEn" },
                values: new object[] { "مغلق", "Terminate", "إقالة", "Terminate" });
        }
    }
}
