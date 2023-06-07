using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addactionfortamheer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[] { new Guid("7d23cd50-8e19-4787-92ed-f6d9858ec558"), "SENDBACKTOREQUESTER", "إعادة إلى مقدم الطلب", "Sendback To Requester", "PRIMARY", false, true, false, true, "إعادة إلى مقدم الطلب", "Sendback To Requester", "Sendback To Requester", "ORANGE" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("7d23cd50-8e19-4787-92ed-f6d9858ec558"));
        }
    }
}
