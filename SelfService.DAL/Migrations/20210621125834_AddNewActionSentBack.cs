using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewActionSentBack : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "CreatedById", "CreatedByName", "CreatedDate", "IsAttachmentRequired", "IsCommentRequired", "IsDeleted", "IsFormValidateBeforeExecuteActionRequired", "LabelAr", "LabelEn", "ModifiedById", "ModifiedByName", "ModifiedDate", "Name", "StyleCode" },
                values: new object[] { new Guid("ec2cd983-befd-4436-8186-d8ee0e48aa07"), "SENT_BACK", "تم إعادته", "Sent Back", "PRIMARY", null, null, null, false, true, null, false, "تم إعادته", "Sent Back", null, null, null, "Sent Back", "ORANGE" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("ec2cd983-befd-4436-8186-d8ee0e48aa07"));
        }
    }
}
