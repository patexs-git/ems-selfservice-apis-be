using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class NewPendingonaccessmanage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("5f0b28ab-fd57-423c-96cc-c7fa982af3b4"), "مدير المنافذ", "Port Manager", "NEBRASPortManager" },
                    { new Guid("d5c5e429-95c0-4f00-83dd-ed488c6901e4"), "مدير إدارة التخطيط الأمني ", "Security Director", "NEBRASSecurityDirector" },
                    { new Guid("a4945e04-1259-4ff6-a817-1311d2a504d1"), "المدير العام للمنافذ", "Ports General Manager", "NEBRASPortsGM" },
                    { new Guid("21ff60f9-2067-4d62-9b09-fd71758b2c17"), "فريق التنفيذ", "Execution Team", "NEBRASExecutionTeam" },
                    { new Guid("3559ca00-412a-4342-8571-490bb404fb47"), "فريق الأمن السيبرانى", "Cyber Security", "NEBRASCyberSecurity" },
                    { new Guid("ba6f8b8e-cb39-4140-bb87-1da4e4dbf0cc"), "فريق إدارة الوصول", "Access Management", "NEBRASAccessManagement" },
                    { new Guid("31d659ee-6648-47ad-a12c-9bcf5e60cfb5"), "المالك التقنى للتطبيق", "IT Application Owner", "NEBRASITApplicationOwner" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("21ff60f9-2067-4d62-9b09-fd71758b2c17"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("31d659ee-6648-47ad-a12c-9bcf5e60cfb5"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3559ca00-412a-4342-8571-490bb404fb47"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5f0b28ab-fd57-423c-96cc-c7fa982af3b4"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a4945e04-1259-4ff6-a817-1311d2a504d1"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ba6f8b8e-cb39-4140-bb87-1da4e4dbf0cc"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d5c5e429-95c0-4f00-83dd-ed488c6901e4"));
        }
    }
}
