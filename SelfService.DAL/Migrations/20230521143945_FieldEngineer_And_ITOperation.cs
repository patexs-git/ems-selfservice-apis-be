using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class FieldEngineer_And_ITOperation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("c5f69b47-caa0-43b6-9346-3eef12f532a8"), "مهندس ميداني", "Field Engineer", "FieldEngineer" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("a09e1f94-df0a-43db-93ed-afe1f788ae05"), "عملية تكنولوجيا المعلومات", "IT Operation", "ITOperation" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a09e1f94-df0a-43db-93ed-afe1f788ae05"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("c5f69b47-caa0-43b6-9346-3eef12f532a8"));
        }
    }
}
