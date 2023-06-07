using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AccessManagementExecutionTeam_PendingOnCodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("4b3b4558-19ba-4f20-9bde-c7c93cf1f3c0"), "فريق تنفيذ ذكاء الأعمال", "BI Execution Team", "BIExecutionTeam" },
                    { new Guid("4c63f17d-59df-40b9-9a27-46d846cffdd5"), "فريق تنفيذ EPM", "EPM Execution Team", "EPMExecutionTeam" },
                    { new Guid("51e3a5ef-f1f1-40d5-be53-77a3d4d7a394"), "فتح فريق تنفيذ النص", "OPEN TEXT Execution Team", "OPENTEXTExecutionTeam" },
                    { new Guid("f6b2d560-9cbd-4753-8a3e-e457aa81c819"), "فريق تنفيذ سبلاس", "SPLUS Execution Team", "SPLUSExecutionTeam" },
                    { new Guid("d4e456b1-9bfb-469c-8ab4-adc3e54e0d56"), "فريق تنفيذ BPM", "BPM Execution Team", "BPMExecutionTeam" },
                    { new Guid("bf2dac22-b9ad-428e-978b-ee850e8b2739"), "فريق التنفيذ الإداري", "BORAD MANAGEMENT Execution Team", "BORADMANAGEMENTExecutionTeam" },
                    { new Guid("b26537fd-e3cc-4bae-97f1-ba4eef376cf5"), "فريق تنفيذ عقد ساس الذكي", "SAS SMART CONTRACT ExecutionTeam", "SASSMARTCONTRACTExecutionTeam" },
                    { new Guid("164a014a-cfc5-4af0-acef-c5013002000a"), "فريق التنفيذ", "SAS ExecutionTeam", "SASExecutionTeam" },
                    { new Guid("a191e2c7-c647-4aa1-b356-87c3ff0e0aa2"), "فريق تنفيذ استفسار مؤسسة سما", "SAMA INQUIRY ExecutionTeam", "SAMAINQUIRYExecutionTeam" },
                    { new Guid("9267419e-9a55-40d2-88cd-d36d98de3148"), "فريق تنفيذ إفصاح", "AFSAH ExecutionTeam", "AFSAHExecutionTeam" },
                    { new Guid("e3eb881e-2ad6-446d-bdb1-fbb4ed8bf973"), "فريق التنفيذ NEBRAS", "NEBRAS ExecutionTeam", "NEBRASExecutionTeam" },
                    { new Guid("65044411-eeec-452e-a180-4e7eec028b82"), "فريق التنفيذ إيراد", "ERAD ExecutionTeam", "ERADExecutionTeam" },
                    { new Guid("ef6df088-9b01-4402-80e1-49b8f32c5680"), "فريق تنفيذ DPP", "DPP ExecutionTeam", "DPPExecutionTeam" },
                    { new Guid("5137b59d-8dd0-4372-8fc2-31f2f65e53d7"), "فريق التنفيذ RETT", "RETT ExecutionTeam", "RETTExecutionTeam" },
                    { new Guid("260f70fa-153f-4103-aae4-7423fd4b059e"), "فريق تنفيذ الفاتورة الإلكترونية", "E INVOICE ExecutionTeam", "EINVOICEExecutionTeam" },
                    { new Guid("77ca4bd6-412d-4040-b9b4-94d50988d14e"), "فريق تنفيذ MLSD", "MLSD ExecutionTeam", "MLSDExecutionTeam" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("164a014a-cfc5-4af0-acef-c5013002000a"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("260f70fa-153f-4103-aae4-7423fd4b059e"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4b3b4558-19ba-4f20-9bde-c7c93cf1f3c0"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4c63f17d-59df-40b9-9a27-46d846cffdd5"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5137b59d-8dd0-4372-8fc2-31f2f65e53d7"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("51e3a5ef-f1f1-40d5-be53-77a3d4d7a394"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("65044411-eeec-452e-a180-4e7eec028b82"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("77ca4bd6-412d-4040-b9b4-94d50988d14e"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("9267419e-9a55-40d2-88cd-d36d98de3148"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a191e2c7-c647-4aa1-b356-87c3ff0e0aa2"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b26537fd-e3cc-4bae-97f1-ba4eef376cf5"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("bf2dac22-b9ad-428e-978b-ee850e8b2739"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d4e456b1-9bfb-469c-8ab4-adc3e54e0d56"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e3eb881e-2ad6-446d-bdb1-fbb4ed8bf973"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ef6df088-9b01-4402-80e1-49b8f32c5680"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f6b2d560-9cbd-4753-8a3e-e457aa81c819"));
        }
    }
}
