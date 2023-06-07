using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddSelfJoinRelationToServiceTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ParentId",
                table: "Services",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Services_ParentId",
                table: "Services",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Services_Services_ParentId",
                table: "Services",
                column: "ParentId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Services_Services_ParentId",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_ParentId",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "Services");
        }
    }
}
