using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddSeedActions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[] { new Guid("c6a7c11b-7423-42af-9ea9-bd448c0404a5"), "NEED_MORE_INFO", "المزيد من المعلومات", "More Info", "PRIMARY", false, true, false, true, "طلب المزيد من المعلومات", "Need More Info", "Need More Information", "ORANGE" });

            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[] { new Guid("c88b1952-65ba-4aeb-9f91-9ea2aaec17bd"), "FILL_DATA", "تم ملء البيانات", "Data Filled", "PRIMARY", false, false, false, false, "إملأ البيانات", "Fill Data", "Fill Data", "BLUE" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("c6a7c11b-7423-42af-9ea9-bd448c0404a5"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("c88b1952-65ba-4aeb-9f91-9ea2aaec17bd"));
        }
    }
}
