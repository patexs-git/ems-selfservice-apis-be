using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class add_ApproveWithAirLineAction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[] { new Guid("0d4989e1-2b6e-4da5-b6fd-5ef9db592e29"), "APPROVE_With_AirLine", "تمت الموافقة", "Approved", "PRIMARY", false, false, true, false, "موافقة مع حجز التذاكر", "Approve With AirLine", "Approve", "GREEN" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("0d4989e1-2b6e-4da5-b6fd-5ef9db592e29"));
        }
    }
}
