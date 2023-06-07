using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateCategorySeeds : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("89cdc913-10c7-494f-bc92-c3982fabbf82"),
                column: "NameAr",
                value: "الإبلاغ عن مشكلة");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("89cdc913-10c7-494f-bc92-c3982fabbf82"),
                column: "NameAr",
                value: "الابلاغ عن مشاكل");
        }
    }
}
