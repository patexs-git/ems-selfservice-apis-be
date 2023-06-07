using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addactionsMANAGER_GRIEVANCE_REJECTREQUESTER_GRIEVANCE_REJECT : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[,]
                {
                    { new Guid("09e9b6f5-d613-474c-a68b-af3d0955b087"), "MANAGER_GRIEVANCE_REJECT", "رفض التظلم", "Reject Grievance", "SECONDARY", false, true, false, false, "رفض التظلم", "Reject Grievance", "Reject", "RED" },
                    { new Guid("d65d61d9-2325-4884-8488-3bb758fa77a2"), "REQUESTER_GRIEVANCE_REJECT", "رفض التسوية والتصعيد", "Reject Settlement and escalate", "SECONDARY", false, true, false, false, "رفض التسوية والتصعيد", "Reject Settlement and escalate", "Reject Settlement and escalate", "RED" },
                    { new Guid("eb11f6b4-ca94-4fcb-b622-b55535048fca"), "MANAGER_GRIEVANCE_APPROVE", "تأييد تظلم الموظف", "Support Requester Grievance", "PRIMARY", false, false, false, false, "تأييد تظلم الموظف", "Support Requester Grievance", "Support Requester Grievance", "GREEN" },
                    { new Guid("799f0f04-9945-4f63-a43f-feb2dfca6663"), "REQUESTER_GRIEVANCE_APPROVE", "القبول بالتسوية واغلاق الطلب", "Accept Settlement and close", "PRIMARY", false, false, false, false, "القبول بالتسوية واغلاق الطلب", "Accept Settlement and close", "Complete", "GREEN" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("09e9b6f5-d613-474c-a68b-af3d0955b087"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("799f0f04-9945-4f63-a43f-feb2dfca6663"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("d65d61d9-2325-4884-8488-3bb758fa77a2"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("eb11f6b4-ca94-4fcb-b622-b55535048fca"));
        }
    }
}
