using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class setIsCommentRequiredToTrueInActionNOT_ACCEPTABLE : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("6b160069-85ae-47b5-8002-7b8b492b2268"),
                column: "IsCommentRequired",
                value: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("6b160069-85ae-47b5-8002-7b8b492b2268"),
                column: "IsCommentRequired",
                value: false);
        }
    }
}
