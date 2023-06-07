using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewActionsForEMS : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("799f0f04-9945-4f63-a43f-feb2dfca6863"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn", "Name" },
                values: new object[] { "Published", "Publish", "Publish" });

            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[,]
                {
                    { new Guid("29209be5-164c-4af3-9624-628176b62680"), "CLEAR", "نظيف", "Clear", "PRIMARY", false, false, false, false, "نظيف", "Clear", "Clear", "GREEN" },
                    { new Guid("3ad1b789-fe2e-4b0f-b3a0-85a47f9b1065"), "NOT_CLEAR", "غير نظيف", "Not Clear", "SECONDARY", false, false, false, false, "غير نظيف", "Not Clear", "Not Clear", "RED" },
                    { new Guid("cf189b8f-b8e0-4189-88c7-59c71123aabc"), "CONSULT", "شاور", "Consult", "PRIMARY", false, true, false, false, "شاور", "Consult", "Consult", "GREEN" },
                    { new Guid("0290ed81-171f-44c6-a053-d2f4a2e56d38"), "SUBMIT", "تأكيد", "Submit", "PRIMARY", false, false, false, false, "تأكيد", "Submit", "Submit", "GREEN" },
                    { new Guid("1f18be88-e4aa-43ae-af4e-bd2050d077ca"), "SENDBACK_TO_RECRUITER", "تم إعادته إلي اخصائي التوظيف", "Sent Back To Recruiter", "PRIMARY", false, false, false, false, "إعادة الطلب إلي اخصائي التوظيف", "Send Back To Recruiter", "Send Back To Recruiter", "ORANGE" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("0290ed81-171f-44c6-a053-d2f4a2e56d38"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("1f18be88-e4aa-43ae-af4e-bd2050d077ca"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("29209be5-164c-4af3-9624-628176b62680"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3ad1b789-fe2e-4b0f-b3a0-85a47f9b1065"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("cf189b8f-b8e0-4189-88c7-59c71123aabc"));

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("799f0f04-9945-4f63-a43f-feb2dfca6863"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn", "Name" },
                values: new object[] { "PUBLISH", "PUBLISH", "PUBLISH" });
        }
    }
}
