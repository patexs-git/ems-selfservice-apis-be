using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addPendingOnCodes_for_endofservice : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("a9891ed7-490f-470c-a172-d93ce87003ff"), "وكيل المحافظ لرأس المال البشري", "Human Capital Deputy Governor", "HumanCapitalDeputyGovernor" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("021f0267-f223-443a-991d-9acf395f9e6d"), "مدير عام عمليات رأس المال البشري", "Human Capital Operational General Manager", "HCOperationalGeneralManager" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("021f0267-f223-443a-991d-9acf395f9e6d"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a9891ed7-490f-470c-a172-d93ce87003ff"));
        }
    }
}
