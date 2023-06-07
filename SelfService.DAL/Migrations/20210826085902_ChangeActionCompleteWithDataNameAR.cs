using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class ChangeActionCompleteWithDataNameAR : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("b7f3cf31-fd59-4ac8-b2a3-91bb1dd47c62"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "تم اكمال الطلب", "تم اكمال الطلب" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("b7f3cf31-fd59-4ac8-b2a3-91bb1dd47c62"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "تم اكتمال الطلب", "تم اكتمال الطلب" });
        }
    }
}
