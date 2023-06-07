using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addIshidden : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsHidden",
                table: "Tasks",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589962"), "المجند", "Recruiter", "Recruiter" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589962"));

            migrationBuilder.DropColumn(
                name: "IsHidden",
                table: "Tasks");
        }
    }
}
