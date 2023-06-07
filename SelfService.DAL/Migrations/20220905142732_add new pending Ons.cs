using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addnewpendingOns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[,]
                {
                    { new Guid("bd095181-94f2-40e5-b22c-15bae57c1859"), "TERMINATE", "مغلق", "TERMINATE", null, false, false, false, false, "إقالة", "TERMINATE", "TERMINATE", "RED" },
                    { new Guid("1bfeebbb-9312-42bf-9d69-e3e0f4ab1e9e"), "SENDBACK_TO_REQUESTER", "اعادة ارسال لمقدم الطلب", "SENDBACK_TO_REQUESTER", null, false, false, false, false, "اعادة ارسال لمقدم الطلب", "SENDBACK_TO_REQUESTER", "SENDBACK_TO_REQUESTER", "PURPLE" }
                });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("c486cc3c-65f4-452a-9eb5-6ab2864108f0"), "ممثل الموارد البشرية", "HR Representative", "HRRepresentative" },
                    { new Guid("1bd439df-c202-4a78-862e-3266c1508a54"), "مدير مركز رعاية الموظفين", "Employee Care Center Manager", "EmployeeCareCenterManager" },
                    { new Guid("99c68dae-5891-419d-993c-8a7fdce0d230"), "اللجنة القانونية للعقوبات والمخالفات", "Legal committee Of Sanctions and  Violations", "LegalOfSanctionsViolations" },
                    { new Guid("82da8860-60a6-4c26-bca7-96cdb89cd982"), "مدير خدمة الموارد البشرية", "HR Service Director", "HRServiceDirector" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("1bfeebbb-9312-42bf-9d69-e3e0f4ab1e9e"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("bd095181-94f2-40e5-b22c-15bae57c1859"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1bd439df-c202-4a78-862e-3266c1508a54"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("82da8860-60a6-4c26-bca7-96cdb89cd982"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("99c68dae-5891-419d-993c-8a7fdce0d230"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("c486cc3c-65f4-452a-9eb5-6ab2864108f0"));
        }
    }
}
