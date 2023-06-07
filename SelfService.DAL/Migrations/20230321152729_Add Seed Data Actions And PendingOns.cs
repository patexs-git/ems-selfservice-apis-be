using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddSeedDataActionsAndPendingOns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("be066e79-81a6-4154-ac65-863107a41e06"),
                column: "ActionCode",
                value: "SET_INTERVIEW");

            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[] { new Guid("5f45b52c-8b93-4bb9-a0e6-b0e09bf56090"), "CONSULT", "تمت المشاورة", "Consulted", "PRIMARY", false, true, true, false, "مشاورة", "Consult", "Consult", "GREEN" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1ec58bfc-dd7f-47f8-baaa-b714a6e9fd76"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "لجنة التقييم", "Evaluation Committee" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589962"),
                column: "NameAr",
                value: "اخصائي التوظيف");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("739b23c0-dae2-460f-b9aa-e927ef03b236"),
                column: "PendingOnCode",
                value: "ZATCAAcademy");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("dd728325-6045-4d8c-a5d9-f4ded45028f2"),
                column: "PendingOnCode",
                value: "EMSSystem");

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("437f9059-d29f-4157-b79b-75a9c5896e3e"), "شريك الأعمال لرأس المال البشري", "HR Business Partner", "EMSHRBusinessPartner" },
                    { new Guid("fcaee50c-0540-48bc-9c47-853e3b846319"), "مدير التوظيف", "Hiring Manager", "HiringManager" },
                    { new Guid("014340e7-2614-46b6-9797-0a8395dc01bd"), "المدير العام للقطاع", "GM of Business Unit", "GMOfHiringManager" },
                    { new Guid("71ba92ef-9c64-447b-b2bb-e0d97b0b0715"), "نائب المحافظ عن القطاع", "Deputy Governor of Business Unit", "DeputyGovernorOfHiringManager" },
                    { new Guid("490b22b4-ecab-4a71-a998-a8b5b2c8d7cd"), "وحدة التحري الأمني", "Security Unit", "SecurityOperations" },
                    { new Guid("bb916ef8-799a-4314-ac4e-4bb0e39dd754"), "فريق التعويضات", "Compensation Team", "EMSCompensation" },
                    { new Guid("66466cef-764b-4e52-916a-818fae15fe4b"), "مدير التعويضات", "Compensation Manager", "EMSCompensationTeamManager" },
                    { new Guid("882ea42e-1881-4b1d-b191-94124088eb11"), "المدير العام للمواهب والأداء", "GM of Talent & Performance", "EMSGMTalentManagementAndPerformance" },
                    { new Guid("cea4d476-1b17-4f47-b088-94f4ae71b3c9"), "نائب المحافظ", "Deputy Governor HR", "EMSDeputyGovernorHR" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("5f45b52c-8b93-4bb9-a0e6-b0e09bf56090"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("014340e7-2614-46b6-9797-0a8395dc01bd"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("437f9059-d29f-4157-b79b-75a9c5896e3e"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("490b22b4-ecab-4a71-a998-a8b5b2c8d7cd"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("66466cef-764b-4e52-916a-818fae15fe4b"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("71ba92ef-9c64-447b-b2bb-e0d97b0b0715"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("882ea42e-1881-4b1d-b191-94124088eb11"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("bb916ef8-799a-4314-ac4e-4bb0e39dd754"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cea4d476-1b17-4f47-b088-94f4ae71b3c9"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("fcaee50c-0540-48bc-9c47-853e3b846319"));

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("be066e79-81a6-4154-ac65-863107a41e06"),
                column: "ActionCode",
                value: "SELECT");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1ec58bfc-dd7f-47f8-baaa-b714a6e9fd76"),
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "أعضاء المقابلة", "Interview Panel" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589962"),
                column: "NameAr",
                value: "المجند");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("739b23c0-dae2-460f-b9aa-e927ef03b236"),
                column: "PendingOnCode",
                value: "ZatcaAcademy");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("dd728325-6045-4d8c-a5d9-f4ded45028f2"),
                column: "PendingOnCode",
                value: "EMSSytem");
        }
    }
}
