using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddPendingOnCodeforEscalation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4f1c0834-893d-4dad-a656-a30c80caa54d"));

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("f577e0a4-f0c7-496c-af3b-537851e9476a"), "مشرفي التحقيقات", "Investigation supervisors", "InvestigationSupervisors" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f577e0a4-f0c7-496c-af3b-537851e9476a"));

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("4f1c0834-893d-4dad-a656-a30c80caa54d"), "مشرفي التحقيقات", "Investigation supervisors", "InvestigationSupervisors" });
        }
    }
}
