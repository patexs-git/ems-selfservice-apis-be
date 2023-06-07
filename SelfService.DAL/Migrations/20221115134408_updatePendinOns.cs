using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatePendinOns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("7a60aa66-ec4a-4572-b121-6e46fba7713e"), "مدير إدارة عناية الموظفين", "Employee Care Director", "EmployeeCareDirector" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("17d1947c-f1ed-4780-a1a4-0dc49fa88a15"), "مدير إدارة تدريب الخريجين والمتدربين", "Graduates & Interns Training Director", "TalentDevelopmentDirector" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("e297e26f-acc4-4d62-8a69-4393f96d513f"), "وكيل المحافظ لرأس المال البشري", "Human Capital Deputy Governor", "HCDeputyGovernor" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("17d1947c-f1ed-4780-a1a4-0dc49fa88a15"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7a60aa66-ec4a-4572-b121-6e46fba7713e"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e297e26f-acc4-4d62-8a69-4393f96d513f"));
        }
    }
}
