using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addNewActionTRANSFERCUSTOM : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[] { new Guid("3bdace7e-bd37-4aa1-87e3-828d391b57b6"), "TRANSFERCUSTOM", "نقل مخصص", "TRANSFER CUSTOM", "PRIMARY", false, true, true, false, "نقل مخصص", "TRANSFER CUSTOM", "TRANSFERCUSTOM", "GREEN" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3bdace7e-bd37-4aa1-87e3-828d391b57b6"));
        }
    }
}
