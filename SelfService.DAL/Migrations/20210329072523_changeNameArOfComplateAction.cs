using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class changeNameArOfComplateAction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("b78822e6-a989-47d8-86a9-e456a3086627"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "اكتمل الطلب", "اكتمل الطلب" });

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("b7f3cf31-fd59-4ac8-b2a3-91bb1dd47c62"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "اكتمل الطلب", "اكتمل الطلب" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("b78822e6-a989-47d8-86a9-e456a3086627"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "اكمل الطلب", "إكمال الطلب" });

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("b7f3cf31-fd59-4ac8-b2a3-91bb1dd47c62"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "اكمل الطلب", "إكمال الطلب" });
        }
    }
}
