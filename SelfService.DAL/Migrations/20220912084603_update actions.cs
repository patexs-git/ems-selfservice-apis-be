using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updateactions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("64852798-f5c0-4e25-b9ea-c20bac7b2d5c"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn", "StyleCode" },
                values: new object[] { "Resolved", "Resolved", "GREEN2" });

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("861bb792-c05f-4a6e-804f-6f5d41f6b804"),
                column: "LabelEn",
                value: "Need Support");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("64852798-f5c0-4e25-b9ea-c20bac7b2d5c"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn", "StyleCode" },
                values: new object[] { "Update Policy", "Update Policy", "GREEN" });

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("861bb792-c05f-4a6e-804f-6f5d41f6b804"),
                column: "LabelEn",
                value: "Update Policy");
        }
    }
}
