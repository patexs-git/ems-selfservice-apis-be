using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewActionRECONFIRM : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[] { new Guid("6d22d3c3-fae0-4d2d-8d65-52d98e589962"), "RECONFIRM", "إعادة الطلب للمدير المباشر لتأكيد مباشرة العمل", "Reconfirm", null, false, false, false, false, "إعادة الطلب للمدير المباشر لتأكيد مباشرة العمل", "Reconfirm", "Reconfirm", "GREEN" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("6d22d3c3-fae0-4d2d-8d65-52d98e589962"));
        }
    }
}
