using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewActionAPPROVE_WITH_ATTACHMENT : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "CreatedById", "CreatedByName", "CreatedDate", "IsAttachmentRequired", "IsCommentRequired", "IsDeleted", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "ModifiedById", "ModifiedByName", "ModifiedDate", "Name", "StyleCode" },
                values: new object[] { new Guid("b257f2a0-77ff-48b9-a671-eed902e4fae4"), "APPROVE_WITH_ATTACHMENT", "تمت الموافقة", "Approved", "PRIMARY", null, null, null, true, false, null, true, false, "موافقة", "Approve", null, null, null, "Approve", "GREEN" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("b257f2a0-77ff-48b9-a671-eed902e4fae4"));
        }
    }
}
