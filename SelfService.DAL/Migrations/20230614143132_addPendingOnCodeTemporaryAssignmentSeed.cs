using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddPendingOnCodeTemporaryAssignmentSeed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("cfbc592b-0074-4753-9b0b-1df2ffd55b9e"), "المدير الثاني (الحالي)", "Second Manager (Current)", "LineManager" },
                    { new Guid("11c02ba8-8762-453c-bf22-348f26dc30d2"), "المدير المستقبلي", "Future Manager", "FutureManager" },
                    { new Guid("bcc7ddc7-107f-4a87-ab56-876c46c2551e"), "المدير الثاني المستقبلي", "Second Manager (Future)", "ManagerOfFutureManager" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("11c02ba8-8762-453c-bf22-348f26dc30d2"));
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("bcc7ddc7-107f-4a87-ab56-876c46c2551e"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("cfbc592b-0074-4753-9b0b-1df2ffd55b9e"));
        }
    }
}
