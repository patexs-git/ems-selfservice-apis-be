using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addnewpendingOnsandactions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[,]
                {
                    { new Guid("861bb792-c05f-4a6e-804f-6f5d41f6b804"), "NEEDSUPPORT", "طلب الدعم", "Need Support", null, false, true, false, false, "طلب الدعم", "Update Policy", "NeedSupport", "PURPULE" },
                    { new Guid("64852798-f5c0-4e25-b9ea-c20bac7b2d5c"), "RESOLVED", "تم الرد", "Update Policy", null, false, true, false, false, "تم الرد", "Update Policy", "Resolved", "GREEN" }
                });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("e70d6300-5139-4d7e-a9c3-6def76f21747"), "مجموعة وحدة المعالجة المركزية", "Central Processing Unit", "CPUOfficers" },
                    { new Guid("d0e571df-1606-4c6c-925a-51790e2a672c"), "مجموعة وحدة المعالجة المركزية – المستوى الثاني", "Central Processing Unit Level-1", "CPUL2Officers" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("64852798-f5c0-4e25-b9ea-c20bac7b2d5c"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("861bb792-c05f-4a6e-804f-6f5d41f6b804"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d0e571df-1606-4c6c-925a-51790e2a672c"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e70d6300-5139-4d7e-a9c3-6def76f21747"));
        }
    }
}
