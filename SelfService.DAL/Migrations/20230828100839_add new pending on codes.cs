using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addnewpendingoncodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("ca4065c5-3579-4337-8571-bb4a01d33bf1"), "المدير المباشر الجديد", "New Direct Manager", "NewDM" },
                    { new Guid("7673621b-fee1-45dd-9453-94e28b0907df"), "مالك الإجراء", "Business Owner", "IRBusinessOwner" },
                    { new Guid("7144dd02-ba58-4f82-9005-51bc9bda03e4"), "فريق الطلب", "Demand Team", "IRDemandTeam" },
                    { new Guid("10753a88-f03b-4f83-8a68-ac3447f4eaee"), "مدير عام", "General Manager", "IRGeneralManager" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("10753a88-f03b-4f83-8a68-ac3447f4eaee"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7144dd02-ba58-4f82-9005-51bc9bda03e4"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("7673621b-fee1-45dd-9453-94e28b0907df"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ca4065c5-3579-4337-8571-bb4a01d33bf1"));
        }
    }
}
