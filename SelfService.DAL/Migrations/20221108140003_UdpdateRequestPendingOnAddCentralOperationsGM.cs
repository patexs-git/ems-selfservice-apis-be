using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UdpdateRequestPendingOnAddCentralOperationsGM : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("9d878853-1a44-4891-94e5-379e6a6547ab"), "مدير عام العمليات المركزية", "Central Operations General Manager", "CentralOperationsGM" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("9d878853-1a44-4891-94e5-379e6a6547ab"));
        }
    }
}
