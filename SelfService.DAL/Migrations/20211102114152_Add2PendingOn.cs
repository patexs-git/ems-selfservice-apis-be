using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class Add2PendingOn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("baa7f9ca-ac48-4e92-b4f2-94b28aacb346"), "مدير مركز رعاية الموظفين", "Employee Care Center Manager", "EmployeeCareCenterManager" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("8a9ec128-617a-4556-aa51-ebc6a04c2aaa"), "مدير خدمات رأس المال البشري", "Human Capital Services Director", "HumanCapitalServicesDirector" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8a9ec128-617a-4556-aa51-ebc6a04c2aaa"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("baa7f9ca-ac48-4e92-b4f2-94b28aacb346"));
        }
    }
}
