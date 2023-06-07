using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddAndUpdateActionInitializer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3bdace7e-bd37-4aa1-87e3-828d391b57b6"),
                columns: new[] { "ActionTakenLabelAr", "ActionTakenLabelEn", "LabelAr", "LabelEn", "Name" },
                values: new object[] { "نقل", "TRANSFER ", "نقل", "TRANSFER", "TRANSFER" });

            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[] { new Guid("1912ad22-4409-4044-ae83-8e5aa1392525"), "INFORMEMPLOYEE", "أبلاغ موظف", "Inform Employee", null, false, true, false, false, "أبلاغ موظف", "Inform Employee", "Inform Employee", "RED" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("1912ad22-4409-4044-ae83-8e5aa1392525"));

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3bdace7e-bd37-4aa1-87e3-828d391b57b6"),
                columns: new[] { "ActionTakenLabelAr", "ActionTakenLabelEn", "LabelAr", "LabelEn", "Name" },
                values: new object[] { "نقل مخصص", "TRANSFER CUSTOM", "نقل مخصص", "TRANSFER CUSTOM", "TRANSFERCUSTOM" });
        }
    }
}
