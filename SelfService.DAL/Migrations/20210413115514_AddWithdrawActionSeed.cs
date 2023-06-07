using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddWithdrawActionSeed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "CreatedById", "CreatedByName", "CreatedDate", "IsAttachmentRequired", "IsCommentRequired", "IsDeleted", "IsFormValidateBeforeExecuteActionRequired", "LabelAr", "LabelEn", "ModifiedById", "ModifiedByName", "ModifiedDate", "Name", "StyleCode" },
                values: new object[] { new Guid("0f098953-4b91-4f0f-a71f-4a0b9bb0c263"), "WITHDRAW", "تم إلغاء الطلب", "Withdrawn", "PRIMARY", null, null, null, false, false, null, false, "الغاء الطلب", "Withdraw", null, null, null, "Withdraw", "GRAY" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("0f098953-4b91-4f0f-a71f-4a0b9bb0c263"));
        }
    }
}
