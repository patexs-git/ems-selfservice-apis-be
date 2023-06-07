using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updaterequestActions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CustomAction",
                table: "Tasks",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[] { new Guid("0d515337-d758-4622-86eb-91a21b97452a"), "ASSIGN", "تم التعيين", "Assign", "PRIMARY", false, false, true, false, "تعيين", "ASSIGN", "ASSIGN", "GREEN" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("a0b7389e-05f5-495d-ae00-fa4705c12ea4"), "موظف المشتريات", "Procurement Employee", "InvoiceProcurement" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("0d515337-d758-4622-86eb-91a21b97452a"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a0b7389e-05f5-495d-ae00-fa4705c12ea4"));

            migrationBuilder.DropColumn(
                name: "CustomAction",
                table: "Tasks");
        }
    }
}
