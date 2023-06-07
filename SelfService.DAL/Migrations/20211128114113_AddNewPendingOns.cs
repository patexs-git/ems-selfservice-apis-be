using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewPendingOns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("59622674-8e46-4292-a35d-0795bc59c2e2"), "رئيس قسم العمليات المركزية", "Central Operations Section Head", "CentralOperationsSectionHead" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("544081dd-0d91-4139-8b28-4eacd71dda63"), "مدير مساعد العمليات المركزية", "Assist Director Central Operations", "AssistDirectorCentralOperations" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("2d8c50ab-f7a7-4391-b99b-43678e9647bd"), "مدير العمليات المركزية", "Director Central Operations", "DirectorCentralOperations" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2d8c50ab-f7a7-4391-b99b-43678e9647bd"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("544081dd-0d91-4139-8b28-4eacd71dda63"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("59622674-8e46-4292-a35d-0795bc59c2e2"));
        }
    }
}
