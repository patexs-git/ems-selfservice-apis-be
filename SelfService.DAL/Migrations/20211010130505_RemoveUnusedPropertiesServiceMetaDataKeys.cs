using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class RemoveUnusedPropertiesServiceMetaDataKeys : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceMetaDataKeys_Services_ServiceId",
                table: "ServiceMetaDataKeys");

            migrationBuilder.DropIndex(
                name: "IX_ServiceMetaDataKeys_Key",
                table: "ServiceMetaDataKeys");

            migrationBuilder.DropIndex(
                name: "IX_ServiceMetaDataKeys_KeyCode",
                table: "ServiceMetaDataKeys");

            migrationBuilder.DropIndex(
                name: "IX_ServiceMetaDataKeys_ServiceId",
                table: "ServiceMetaDataKeys");

            migrationBuilder.DropColumn(
                name: "Key",
                table: "ServiceMetaDataKeys");

            migrationBuilder.DropColumn(
                name: "KeyCode",
                table: "ServiceMetaDataKeys");

            migrationBuilder.DropColumn(
                name: "ServiceId",
                table: "ServiceMetaDataKeys");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Key",
                table: "ServiceMetaDataKeys",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KeyCode",
                table: "ServiceMetaDataKeys",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ServiceId",
                table: "ServiceMetaDataKeys",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_ServiceMetaDataKeys_Key",
                table: "ServiceMetaDataKeys",
                column: "Key",
                unique: true,
                filter: "[Key] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceMetaDataKeys_KeyCode",
                table: "ServiceMetaDataKeys",
                column: "KeyCode",
                unique: true,
                filter: "[KeyCode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceMetaDataKeys_ServiceId",
                table: "ServiceMetaDataKeys",
                column: "ServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceMetaDataKeys_Services_ServiceId",
                table: "ServiceMetaDataKeys",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
