using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EndOfServicePendingOn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("ecdb6d59-be9c-449d-a934-b31c6c24bd97"), "المدير المباشر ", "Line Manager", "LineManager" },
                    { new Guid("3899fe57-64a1-4a90-b9b3-2c5be8aa83e4"), "موظف رأس المال البشري", "Human Capital Officer", "HumanCapitalOfficer" },
                    { new Guid("4f72128d-db2f-438f-a284-422bf85d1480"), "وكيل محافظ رأس المال البشري", "Deputy Governor of Human Capital Department", "DeputyGovernorHCDepartment" },
                    { new Guid("ae6911c7-c7f7-4cf4-aeca-c3137e35373a"), "مدير عمليات رأس المال البشري", "Human Capital Operational Manager", "HCOperationalManager" },
                    { new Guid("4b908952-a005-41d4-a364-794990158915"), "إدارة تطوير الكفاءات", "Competency Development Management", "CompetencyDevManagement" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("3899fe57-64a1-4a90-b9b3-2c5be8aa83e4"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4b908952-a005-41d4-a364-794990158915"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4f72128d-db2f-438f-a284-422bf85d1480"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ae6911c7-c7f7-4cf4-aeca-c3137e35373a"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ecdb6d59-be9c-449d-a934-b31c6c24bd97"));
        }
    }
}
