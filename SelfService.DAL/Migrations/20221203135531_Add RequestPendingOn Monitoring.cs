using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddRequestPendingOnMonitoring : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("7ec3640f-770d-49a1-bab0-74906572956b"), "مراقب مساعد المراقبة والجودة مختص", "Seasoned Monitoring & Quality Associate Controller", "MonitoringQCSeasonedAssociate" },
                    { new Guid("d96ec9b1-f526-45f7-8776-e5fab999fef9"), "مراقب أول المراقبة والجودة", "Monitoring & Quality Senior Controller", "MonitoringQCSeniorSpecialist" },
                    { new Guid("87a0da30-91a0-4fe2-a8f1-0aec3988c2ec"), "إدارة الإتصال الداخلي", "Internal Communication Department", "InternalCommunicationDepartment" },
                    { new Guid("45684ef4-9a4c-4798-a930-3b02772549ad"), "موظف خدمات الموارد البشرية", "Human Resources Services Employee", "EmptyGroupHROvertime" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("45684ef4-9a4c-4798-a930-3b02772549ad"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7ec3640f-770d-49a1-bab0-74906572956b"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("87a0da30-91a0-4fe2-a8f1-0aec3988c2ec"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d96ec9b1-f526-45f7-8776-e5fab999fef9"));
        }
    }
}
