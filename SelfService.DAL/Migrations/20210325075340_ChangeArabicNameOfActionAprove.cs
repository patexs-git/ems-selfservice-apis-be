using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class ChangeArabicNameOfActionAprove : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("8123b50c-9eda-4aca-8bec-29641d047e9c"),
                column: "ActionTakenLabelAr",
                value: "تمت الموافقة التلقائية");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("8ccb301a-6ec2-4cf2-820b-b3fbda94b5bd"),
                column: "ActionTakenLabelAr",
                value: "تمت الموافقة");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("d8b0d0e3-aac6-4a24-9941-1aabc2564cea"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "تمت الموافقة", "موافقة" });

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("febacc20-17cc-449c-ace5-da39545c6438"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "تمت الموافقة", "موافقة" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("8123b50c-9eda-4aca-8bec-29641d047e9c"),
                column: "ActionTakenLabelAr",
                value: "تمت الموافقه التلقائيه");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("8ccb301a-6ec2-4cf2-820b-b3fbda94b5bd"),
                column: "ActionTakenLabelAr",
                value: "تمت الموافقه");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("d8b0d0e3-aac6-4a24-9941-1aabc2564cea"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "تمت الموافقه", "موافقه" });

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("febacc20-17cc-449c-ace5-da39545c6438"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "تمت الموافقه", "موافقه" });
        }
    }
}
