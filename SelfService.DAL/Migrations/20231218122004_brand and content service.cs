using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class brandandcontentservice : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[,]
                {
                    { new Guid("b4f655a6-9499-4329-9ec4-a7e19fe31bd6"), "DECLINE", "مرفوض", "Decline", "SECONDARY", false, true, false, false, "رفض", "Decline", "Decline", "RED" },
                    { new Guid("bfe8a48b-d652-4738-a902-0b539f8312ad"), "SENDTOTEAMUSER", "تم إعادته الى الفريق", "Send To Team User", "PRIMARY", false, true, false, true, "إعادة الطلب الى الفريق", "Send To Team User", "Send To Team User", "ORANGE" }
                });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("7c5a2ef2-34a4-4bef-a5d7-5e49c20f73d3"), "Requester Director", "Requester Director", "N3Manager" },
                    { new Guid("eeee664e-2727-4f69-b177-9728c9bdb927"), "Requester Director", "Requester Director", "N2Manager" },
                    { new Guid("cff415bb-2ade-4f49-9d3e-f8303eb5b32d"), "مدير إدارة الهوية", "Brand Director", "BrandDirector" },
                    { new Guid("f302be0d-eb06-493b-b927-863d3e85531f"), "مدير إدارة المحتوى", "Content Director", "ContentDirector" },
                    { new Guid("dee475f4-101f-48fa-b755-274aeb1d0009"), "فريق إدارة الهوية", "Brand Team", "BrandTeam" },
                    { new Guid("47d4d814-3795-4419-a74e-a626acc5a1e5"), "فريق إدارة المحتوى", "Content Team", "ContentTeam" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("b4f655a6-9499-4329-9ec4-a7e19fe31bd6"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("bfe8a48b-d652-4738-a902-0b539f8312ad"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("47d4d814-3795-4419-a74e-a626acc5a1e5"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7c5a2ef2-34a4-4bef-a5d7-5e49c20f73d3"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cff415bb-2ade-4f49-9d3e-f8303eb5b32d"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("dee475f4-101f-48fa-b755-274aeb1d0009"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("eeee664e-2727-4f69-b177-9728c9bdb927"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f302be0d-eb06-493b-b927-863d3e85531f"));
        }
    }
}
