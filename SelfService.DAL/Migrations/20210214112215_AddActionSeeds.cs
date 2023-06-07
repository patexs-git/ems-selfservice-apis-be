using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddActionSeeds : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("b7f3cf31-fd59-4ac8-b2a3-91bb1dd47c62"),
                columns: new[] { "IsCommentRequired", "Name" },
                values: new object[] { true, "CompleteWithData" });

            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "CreatedById", "CreatedByName", "CreatedDate", "IsAttachmentRequired", "IsCommentRequired", "IsDeleted", "IsFormValidateBeforeExecuteActionRequired", "LabelAr", "LabelEn", "ModifiedById", "ModifiedByName", "ModifiedDate", "Name", "StyleCode" },
                values: new object[] { new Guid("b78822e6-a989-47d8-86a9-e456a3086627"), "COMPLETE_NO_DATA", "اكمل الطلب", "Completed", "PRIMARY", null, null, null, false, false, null, false, "إكمال الطلب", "Complete", null, null, null, "CompleteWithoutData", "GREEN" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("b78822e6-a989-47d8-86a9-e456a3086627"));

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("b7f3cf31-fd59-4ac8-b2a3-91bb1dd47c62"),
                columns: new[] { "IsCommentRequired", "Name" },
                values: new object[] { false, "CompleteWithoutData" });
        }
    }
}
