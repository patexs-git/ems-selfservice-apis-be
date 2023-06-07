using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class changeIsCommentRequiredFlag : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3d439074-e07a-4fef-82ea-a6ec441e42b4"),
                column: "IsCommentRequired",
                value: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3d439074-e07a-4fef-82ea-a6ec441e42b4"),
                column: "IsCommentRequired",
                value: false);
        }
    }
}
