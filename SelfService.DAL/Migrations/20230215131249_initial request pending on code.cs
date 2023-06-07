using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class initialrequestpendingoncode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("0b601b8b-9147-4c52-849e-c0a54e326eca"), "مدير عام تطوير العمليات", "Operations Improvement General Manager", "OperationsImprovementGM" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("929e89ee-de9f-419d-823e-7303d031b261"), "فريق طلبات التغيير", "Demand Team", "DemandTeam" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("0b601b8b-9147-4c52-849e-c0a54e326eca"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("929e89ee-de9f-419d-823e-7303d031b261"));
        }
    }
}
