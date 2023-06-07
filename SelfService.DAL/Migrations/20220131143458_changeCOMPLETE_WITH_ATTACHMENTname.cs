using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class changeCOMPLETE_WITH_ATTACHMENTname : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("df520210-88ea-4d41-8133-641608139e4e"),
                columns: new[] { "ActionTakenLabelAr", "ActionTakenLabelEn", "LabelAr", "LabelEn" },
                values: new object[] { "تم اخلاء الطرف", "Disclaimer Done", "تم اخلاء الطرف", "Disclaimer Done" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("df520210-88ea-4d41-8133-641608139e4e"),
                columns: new[] { "ActionTakenLabelAr", "ActionTakenLabelEn", "LabelAr", "LabelEn" },
                values: new object[] { "تم إكتمال الطلب", "Completed", "تم إكتمال الطلب", "Complete" });
        }
    }
}
