using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EMSRotationUpdateLocalizationForExemptionAction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("9a7ed802-39bb-4753-a060-f3d0b4d66124"),
                columns: new[] { "ActionTakenLabelAr", "ActionTakenLabelEn", "LabelAr" },
                values: new object[] { "استثناء", "Exemption", "استثناء" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("9a7ed802-39bb-4753-a060-f3d0b4d66124"),
                columns: new[] { "ActionTakenLabelAr", "ActionTakenLabelEn", "LabelAr" },
                values: new object[] { "تم اعفاؤه", "Exempted", "إعفاء" });
        }
    }
}
