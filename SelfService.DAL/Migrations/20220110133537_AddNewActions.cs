using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewActions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[] { new Guid("3d439074-e07a-4fef-82ea-a6ec441e42b4"), "RejectedStartingWork", "لم تتم مباشرةالعمل", "RejectedStartingWork", null, false, false, false, false, "لم تتم مباشرةالعمل", "RejectedStartingWork", "RejectedStartingWork", "RED" });

            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[] { new Guid("e279eb14-1149-4e72-bacd-72f6b3c5f1ac"), "ApprovedStartingWork", "تم مباشرة العمل", "ApprovedStartingWork", null, false, false, false, false, "تم مباشرة العمل", "ApprovedStartingWork", "ApprovedStartingWork", "GREEN" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3d439074-e07a-4fef-82ea-a6ec441e42b4"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("e279eb14-1149-4e72-bacd-72f6b3c5f1ac"));
        }
    }
}
