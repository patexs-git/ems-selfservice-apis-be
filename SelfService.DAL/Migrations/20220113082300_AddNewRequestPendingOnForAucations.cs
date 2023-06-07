using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewRequestPendingOnForAucations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("d4b8b2a7-c23a-46f8-b7e2-0e0719411d5c"), "رئيس قسم المزادات", "Auctions Section Head", "AuctionsSectionHead" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("039b72ce-8ee2-4078-ac5c-73230460c58b"), "مدير مساعد الديون", "Debit Assistant Director", "DebitAssistantDirector" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("039b72ce-8ee2-4078-ac5c-73230460c58b"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("d4b8b2a7-c23a-46f8-b7e2-0e0719411d5c"));
        }
    }
}
