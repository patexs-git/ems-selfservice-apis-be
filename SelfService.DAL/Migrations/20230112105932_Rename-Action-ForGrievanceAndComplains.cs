using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class RenameActionForGrievanceAndComplains : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("09e9b6f5-d613-474c-a68b-af3d0955b087"),
                column: "Name",
                value: "Reject");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("799f0f04-9945-4f63-a43f-feb2dfca6663"),
                column: "Name",
                value: "Approve");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("d65d61d9-2325-4884-8488-3bb758fa77a2"),
                column: "Name",
                value: "Reject");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("eb11f6b4-ca94-4fcb-b622-b55535048fca"),
                column: "Name",
                value: "Approve");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("09e9b6f5-d613-474c-a68b-af3d0955b087"),
                column: "Name",
                value: "Reject Grievance");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("799f0f04-9945-4f63-a43f-feb2dfca6663"),
                column: "Name",
                value: "Accept Settlement and close");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("d65d61d9-2325-4884-8488-3bb758fa77a2"),
                column: "Name",
                value: "Reject Settlement and escalate");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("eb11f6b4-ca94-4fcb-b622-b55535048fca"),
                column: "Name",
                value: "Support Requester Grievance");
        }
    }
}
