using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addActionCodesACCEPTED_FOR_HIRINGandNOT_ACCEPTABLE : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[] { new Guid("3f24f353-938d-4216-bbcd-b2b7d9a700cb"), "ACCEPTED_FOR_HIRING", "مقبول للتوظيف", "Accepted for Hiring", null, false, false, false, false, "مقبول للتوظيف", "Accepted for Hiring", "Accepted for Hiring", "GREEN" });

            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[] { new Guid("6b160069-85ae-47b5-8002-7b8b492b2268"), "NOT_ACCEPTABLE", "غير مقبول للتوظيف", "Not Acceptable", null, false, false, false, false, "غير مقبول للتوظيف", "Not Acceptable", "Not Acceptable", "RED" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3f24f353-938d-4216-bbcd-b2b7d9a700cb"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("6b160069-85ae-47b5-8002-7b8b492b2268"));
        }
    }
}
