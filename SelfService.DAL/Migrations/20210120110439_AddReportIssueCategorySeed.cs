using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddReportIssueCategorySeed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "ImageUrl", "NameAr", "NameEn", "ParentId" },
                values: new object[] { new Guid("89cdc913-10c7-494f-bc92-c3982fabbf82"), null, "الابلاغ عن مشاكل", "Report Issues", new Guid("f9eb1316-beb1-4c15-bf97-9013ef3f73d1") });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("89cdc913-10c7-494f-bc92-c3982fabbf82"));
        }
    }
}
