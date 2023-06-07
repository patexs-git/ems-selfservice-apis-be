using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewActionCOMPLETE_WITH_ATTACHMENT : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[] { new Guid("df520210-88ea-4d41-8133-641608139e4e"), "COMPLETE_WITH_ATTACHMENT", "تم إكتمال الطلب", "Completed", "PRIMARY", false, false, false, false, "تم إكتمال الطلب", "Complete", "CompleteWithData", "GREEN" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("df520210-88ea-4d41-8133-641608139e4e"));
        }
    }
}
