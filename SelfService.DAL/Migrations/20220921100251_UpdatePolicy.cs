using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdatePolicy : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("35d9795b-5baf-4cb4-a1c5-4c2dfcbcf02c"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "تحديث السياسة", "تحديث السياسة" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("35d9795b-5baf-4cb4-a1c5-4c2dfcbcf02c"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "تعديل السياسة", "تعديل السياسة" });
        }
    }
}
