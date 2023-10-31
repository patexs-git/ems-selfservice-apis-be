using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewActionForEmsRotationFlow : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RotationStatusId",
                table: "EMSRotationRequests",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[] { new Guid("9a7ed802-39bb-4753-a060-f3d0b4d66124"), "EXEMPTION", "تم اعفاؤه", "Exempted", "PRIMARY", false, true, false, false, "إعفاء", "Exemption", "Exemption", "GREEN" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("9a7ed802-39bb-4753-a060-f3d0b4d66124"));

            migrationBuilder.DropColumn(
                name: "RotationStatusId",
                table: "EMSRotationRequests");
        }
    }
}
