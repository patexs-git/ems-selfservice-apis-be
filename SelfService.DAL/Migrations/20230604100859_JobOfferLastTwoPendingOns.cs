using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class JobOfferLastTwoPendingOns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("8d5f1922-80e7-4cba-b905-febb732c9242"), "Security Pool", "المدير العام لشركاء الأعمال لرأس المال البشري", "HumanCapitalBusinessPartnerGM" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("b8371447-6b5b-4ca5-bc0c-e793dffe4697"), "مدير التوظيف والإعداد", "Hiring And Onboarding Director", "HiringAndOnboardingDirector" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8d5f1922-80e7-4cba-b905-febb732c9242"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b8371447-6b5b-4ca5-bc0c-e793dffe4697"));
        }
    }
}
