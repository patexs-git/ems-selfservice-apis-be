using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class ChangeSeedValueInCategories : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("8e225b9f-28ef-414f-9d64-187e46911b1b"),
                column: "NameAr",
                value: "الإدارة");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("9d791467-799c-4134-804a-139484645ec0"),
                column: "NameAr",
                value: "الإدارة");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("8e225b9f-28ef-414f-9d64-187e46911b1b"),
                column: "NameAr",
                value: "الإداره");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("9d791467-799c-4134-804a-139484645ec0"),
                column: "NameAr",
                value: "الإداره");
        }
    }
}
