using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addnewpendingson : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("cd859ad8-ff7a-4b6a-94ff-a347a46dd875"), "مدير فريق البنية التحتية", "Infrastructure Team Director", "InfrastructureTeamDirector" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("feebf526-a0c9-47e8-bd10-44bdd58e77d7"), "مدير عام فريق البنية التحتية", "Infrastructure Team GM", "InfrastructureTeamGM" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cd859ad8-ff7a-4b6a-94ff-a347a46dd875"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("feebf526-a0c9-47e8-bd10-44bdd58e77d7"));
        }
    }
}
