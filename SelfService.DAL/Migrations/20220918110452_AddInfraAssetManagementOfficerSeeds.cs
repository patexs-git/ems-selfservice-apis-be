using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddInfraAssetManagementOfficerSeeds : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("95a47d54-e47f-4aad-ad68-8fd82cf662c9"), "مسؤولو إدارة أصول البنية التحتية", "Infrastructure Asset Management Officers", "InfraAssetManagementOfficer" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("95a47d54-e47f-4aad-ad68-8fd82cf662c9"));
        }
    }
}
