using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addpendingoncodesmaterials : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("052bd996-189f-409a-947e-6015c4f0cfbc"), "entry Location Executer", "entry Location Executer", "entryLocationExecuter" },
                    { new Guid("e07db067-0f3d-40b7-a96b-cdd4d93a2f0f"), "exit Location Executer", "exit Location Executer", "exitLocationExecuter" },
                    { new Guid("484fde6b-d0d3-4122-b830-6d9d888d9fad"), "entry Exit Pool", "entry Exit Pool", "entryExitPool" },
                    { new Guid("ecc74439-0581-48bd-83b6-b86ac3bcf3a1"), "Security Manager", "Security Manager", "SecurityManager" },
                    { new Guid("0c511c4e-98b3-40cd-b474-2000d0a28bd0"), "Security Pool", "Security Pool", "SecurityPool" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("052bd996-189f-409a-947e-6015c4f0cfbc"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0c511c4e-98b3-40cd-b474-2000d0a28bd0"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("484fde6b-d0d3-4122-b830-6d9d888d9fad"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e07db067-0f3d-40b7-a96b-cdd4d93a2f0f"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ecc74439-0581-48bd-83b6-b86ac3bcf3a1"));
        }
    }
}
