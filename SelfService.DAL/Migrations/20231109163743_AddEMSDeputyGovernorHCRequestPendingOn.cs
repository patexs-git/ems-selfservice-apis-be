using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddEMSDeputyGovernorHCRequestPendingOn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("90746570-8b15-4e42-ac72-c2b1563a6b93"), "وكيل المحافظ لرأس المال البشري", "Deputy Governor of Human Capital", "EMSDeputyGovernorHC" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("90746570-8b15-4e42-ac72-c2b1563a6b93"));
        }
    }
}
