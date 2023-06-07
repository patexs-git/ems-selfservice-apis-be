using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class RenameactionCodeGrievanceAndComplains : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("09e9b6f5-d613-474c-a68b-af3d0955b087"),
                column: "ActionCode",
                value: "MANAGER_GRIEVANCE_REJECT");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("799f0f04-9945-4f63-a43f-feb2dfca6663"),
                column: "ActionCode",
                value: "REQUESTER_GRIEVANCE_APPROVE");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("d65d61d9-2325-4884-8488-3bb758fa77a2"),
                column: "ActionCode",
                value: "REQUESTER_GRIEVANCE_REJECT");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("eb11f6b4-ca94-4fcb-b622-b55535048fca"),
                column: "ActionCode",
                value: "MANAGER_GRIEVANCE_APPROVE");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("09e9b6f5-d613-474c-a68b-af3d0955b087"),
                column: "ActionCode",
                value: "REJECT");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("799f0f04-9945-4f63-a43f-feb2dfca6663"),
                column: "ActionCode",
                value: "APPROVE");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("d65d61d9-2325-4884-8488-3bb758fa77a2"),
                column: "ActionCode",
                value: "REJECT");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("eb11f6b4-ca94-4fcb-b622-b55535048fca"),
                column: "ActionCode",
                value: "APPROVE");
        }
    }
}
