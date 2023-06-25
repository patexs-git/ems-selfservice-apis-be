using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddingSNMSActions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[,]
                {
                    { new Guid("cc642691-d51e-4855-95a3-3afc38d95b55"), "ACCEPTS", "تمت  القبول", "Accepts", "PRIMARY", false, false, true, false, "قبول", "Accepts", "Accepts", "GREEN" },
                    { new Guid("4f7986f2-61fa-4bee-b376-53d037149752"), "PASS", "تمت الموافقة", "Passed", "PRIMARY", false, false, true, false, "موافقة", "Pass", "Pass", "GREEN" },
                    { new Guid("b253a81e-218d-4a2f-9b69-8e068fd90e45"), "FIXED", "تمت  القبول", "Fixed", "PRIMARY", false, false, true, false, "قبول", "Fixed", "Fixed", "GREEN" },
                    { new Guid("0b068c52-95f1-41b1-abd6-d6eb90f7abbd"), "FAIL", "تم الفشل", "Failed", "SECONDARY", false, true, false, false, "فشل", "Fail", "Fail", "RED" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("0b068c52-95f1-41b1-abd6-d6eb90f7abbd"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("4f7986f2-61fa-4bee-b376-53d037149752"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("b253a81e-218d-4a2f-9b69-8e068fd90e45"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("cc642691-d51e-4855-95a3-3afc38d95b55"));
        }
    }
}
