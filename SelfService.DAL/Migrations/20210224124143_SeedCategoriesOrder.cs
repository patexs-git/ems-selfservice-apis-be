using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class SeedCategoriesOrder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("2a5e474f-b319-4f00-8908-6ea092668778"),
                column: "Order",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("8e225b9f-28ef-414f-9d64-187e46911b1b"),
                column: "Order",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f9eb1316-beb1-4c15-bf97-9013ef3f73d1"),
                column: "Order",
                value: 3);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("2a5e474f-b319-4f00-8908-6ea092668778"),
                column: "Order",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("8e225b9f-28ef-414f-9d64-187e46911b1b"),
                column: "Order",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f9eb1316-beb1-4c15-bf97-9013ef3f73d1"),
                column: "Order",
                value: null);
        }
    }
}
