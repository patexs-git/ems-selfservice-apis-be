using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EMSFillVacancyPendingOns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("ea094b94-d446-41fd-84ba-a5c9512103d1"), "نائب/ وكيل المحافظ للقطاع", "Deputy Governor of Business Unit", "EMSDeputyViceGovernorBusiness" },
                    { new Guid("ea094b94-d446-41fd-84ba-c6c9512103d1"), "فريق التدوير الوظيفي", "Mobility Team", "EMSMobilityTeam" },
                    { new Guid("ea094b94-d446-41fd-84ba-b6c9512103d1"), "مدير إدارة التدوير الوظيفي", "Mobility Director", "EMSMobilityDirector" },
                    { new Guid("ea094b94-d446-41fd-84ba-f6c9512103d1"), "المحافظ", "Governor", "EMSGOVERNOR" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ea094b94-d446-41fd-84ba-a5c9512103d1"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ea094b94-d446-41fd-84ba-b6c9512103d1"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ea094b94-d446-41fd-84ba-c6c9512103d1"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ea094b94-d446-41fd-84ba-f6c9512103d1"));
        }
    }
}
