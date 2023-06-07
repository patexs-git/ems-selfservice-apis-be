using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatedeliveredaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("36d261b5-0f9d-4003-bdc4-66fef0e0ea74"),
                column: "IsCommentRequired",
                value: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("36d261b5-0f9d-4003-bdc4-66fef0e0ea74"),
                column: "IsCommentRequired",
                value: true);
        }
    }
}
