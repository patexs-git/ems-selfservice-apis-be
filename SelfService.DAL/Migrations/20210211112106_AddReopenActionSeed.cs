using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddReopenActionSeed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "CreatedById", "CreatedByName", "CreatedDate", "IsAttachmentRequired", "IsCommentRequired", "IsDeleted", "IsFormValidateBeforeExecuteActionRequired", "LabelAr", "LabelEn", "ModifiedById", "ModifiedByName", "ModifiedDate", "Name", "StyleCode" },
                values: new object[] { new Guid("98b286c1-44c6-424e-87a0-01ac2e1838d9"), "REOPEN", "قام بإعادة فتح الطلب", "Reopened", "SECONDARY", null, null, null, false, false, null, false, "إعادة فتح الطلب", "Reopen", null, null, null, "Reopen", "ORANGE" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("98b286c1-44c6-424e-87a0-01ac2e1838d9"));
        }
    }
}
