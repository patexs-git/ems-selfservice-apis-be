using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addnewpendingonforcarservices : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("e7371233-9b26-41a2-8549-71a583cccea2"), "فريق تنسيق الحركة", "Movement Coordination Team", "MovementCoordinationTeam" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("5c82ecf2-3595-4271-a152-e41ff5e380ec"), "مدير إدارة الحركة", "Movement Management Manager", "MovementManagementManager" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5c82ecf2-3595-4271-a152-e41ff5e380ec"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("e7371233-9b26-41a2-8549-71a583cccea2"));
        }
    }
}
