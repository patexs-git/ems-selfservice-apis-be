using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewActionSeed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "CreatedById", "CreatedByName", "CreatedDate", "IsAttachmentRequired", "IsCommentRequired", "IsDeleted", "IsFormValidateBeforeExecuteActionRequired", "LabelAr", "LabelEn", "ModifiedById", "ModifiedByName", "ModifiedDate", "Name", "StyleCode" },
                values: new object[] { new Guid("b7f3cf31-fd59-4ac8-b2a3-91bb1dd47c62"), "COMPLETE", "اكمل الطلب", "Completed", "PRIMARY", null, null, null, false, false, null, false, "إكمال الطلب", "Complete", null, null, null, "CompleteWithoutData", "GREEN" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("b7f3cf31-fd59-4ac8-b2a3-91bb1dd47c62"));
        }
    }
}
