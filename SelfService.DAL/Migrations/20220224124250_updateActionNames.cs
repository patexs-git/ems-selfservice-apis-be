using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updateActionNames : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("297889ba-5cc7-4e7a-b119-5d8b5090ff2b"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn", "Name" },
                values: new object[] { "Transfer to security operation", "Transfer to security operation", "Transfer to security operation" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("297889ba-5cc7-4e7a-b119-5d8b5090ff2b"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn", "Name" },
                values: new object[] { "Transfer", "Transfer", "Transfer" });
        }
    }
}
