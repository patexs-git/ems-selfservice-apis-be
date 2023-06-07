using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddSMSNotificationPendingSeeds : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("4cfd0edb-8804-411a-84d0-35f563c2271c"), "رئيس قسم الإشراف على العمليات ومراقبة العمليات", "Operational Oversight & Operations Monitoring Section Head", "OperationalOversightSectionHead" },
                    { new Guid("80735b47-7fba-4719-a5e0-deda693829ad"), "مدير الإشراف على العمليات ومراقبة العمليات", "Operational Oversight & Operations Monitoring Director", "OperationalOversightDirector" },
                    { new Guid("840825bf-a050-4cdb-a6f8-05564927cbe0"), "موظف مركز الإتصال", "Call Center Officer", "CallCenterOfficer" },
                    { new Guid("8751c1d9-d6d5-411d-9862-ae79c7bd489e"), "مشرف مركز الإتصال", "Call Center Supervisor", "CallCenterSupervisor" },
                    { new Guid("cac12181-33b4-4fe4-a79e-686b805900cf"), "فريق إرسال الإشعارات - الهيئة", "ZATCA Sending Notification Team", "ZATCASendingNotificationTeam" },
                    { new Guid("7c373f5b-6d42-4c66-a1c5-8890592ae1e7"), "فريق إرسال الإشعارات - الأمانة", "GSTC Sending Notification Team", "GSTCSendingNotificationTeam" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4cfd0edb-8804-411a-84d0-35f563c2271c"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7c373f5b-6d42-4c66-a1c5-8890592ae1e7"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("80735b47-7fba-4719-a5e0-deda693829ad"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("840825bf-a050-4cdb-a6f8-05564927cbe0"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8751c1d9-d6d5-411d-9862-ae79c7bd489e"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cac12181-33b4-4fe4-a79e-686b805900cf"));
        }
    }
}
