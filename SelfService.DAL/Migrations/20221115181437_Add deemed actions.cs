using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class Adddeemedactions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[,]
                {
                    { new Guid("29e929fe-5107-4db7-89a4-5361f2d4b53a"), "APPROVE_DEEMED", "تمت الموافقة", "Approved", "PRIMARY", false, false, true, false, "موافقة", "Approve", "Approve", "GREEN" },
                    { new Guid("6f289107-6fc6-44bc-b8a4-a040658d0d23"), "REJECT_DEEMED", "مرفوض", "Rejected", "SECONDARY", false, true, false, false, "رفض", "Reject", "Reject", "RED" },
                    { new Guid("37e828b5-0b29-4e8e-b184-602d2e667334"), "SENDBACK_DEEMED", "تم إعادته", "Sent Back", "PRIMARY", false, true, false, true, "إعادة الطلب", "Send Back", "Send Back", "ORANGE" }
                });

            migrationBuilder.InsertData(
                table: "RequestStatuses",
                columns: new[] { "Id", "NameAr", "NameEn", "ParentId", "StatusCode", "StatusColor" },
                values: new object[] { 16, "تم تعليق الطلب", "Hold", null, "HOLD", "GRAY" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("29e929fe-5107-4db7-89a4-5361f2d4b53a"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("37e828b5-0b29-4e8e-b184-602d2e667334"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("6f289107-6fc6-44bc-b8a4-a040658d0d23"));

            migrationBuilder.DeleteData(
                table: "RequestStatuses",
                keyColumn: "Id",
                keyValue: 16);
        }
    }
}
