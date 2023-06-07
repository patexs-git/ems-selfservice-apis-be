using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewActionAndPendingOn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[] { new Guid("35d9795b-5baf-4cb4-a1c5-4c2dfcbcf02c"), "UpdatePolicy", "تعديل السياسة", "Update Policy", null, false, true, false, false, "تعديل السياسة", "Update Policy", "Update Policy", "RED" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("e8bb1051-239a-4b65-82da-7c5a9f7d6525"), "مدير سياسة الإنفاذ وضمان الجودة", "Enforcement policy and Quality assurance director", "EnforcementPolicyQADirector" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("6d3b996b-855c-4652-90bb-e383e2cae101"), "قسم سياسة الإنفاذ وضمان الجودة", "Enforcement policy and Quality assurance department", "EnforcementPolicyQADepartment" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("35d9795b-5baf-4cb4-a1c5-4c2dfcbcf02c"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6d3b996b-855c-4652-90bb-e383e2cae101"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e8bb1051-239a-4b65-82da-7c5a9f7d6525"));
        }
    }
}
