using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updateactionlabelsendback : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("1bfeebbb-9312-42bf-9d69-e3e0f4ab1e9e"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn" },
                values: new object[] { "Send Back To Requester", "Send Back To Requester" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("1bfeebbb-9312-42bf-9d69-e3e0f4ab1e9e"),
                columns: new[] { "ActionTakenLabelEn", "LabelEn" },
                values: new object[] { "SENDBACK_TO_REQUESTER", "SENDBACK_TO_REQUESTER" });
        }
    }
}
