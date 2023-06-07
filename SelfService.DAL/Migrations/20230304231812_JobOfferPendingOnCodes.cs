using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class JobOfferPendingOnCodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("a837042f-aaf1-457e-8643-e92edf41783b"), "تحديد المصادر وتقييم المدير", "Sourcing And Assessing Director", "SourcingAndAssessingDirector" },
                    { new Guid("8a54485f-26bd-4fea-9249-bbabba73c53b"), "مدير الفوائد والتعويضات", "Benefits and Compensation Director", "CompensationDirector" },
                    { new Guid("b1bced69-2ffc-4dee-9ea2-012cf74bae5b"), "نائب المحافظ HC", "Deputy Governor HC", "HCDeputyGovernor" },
                    { new Guid("2caff438-4fed-4907-a6fc-f4e3396d17de"), "مدير عام المواهب", "Talent General Director", "TalentGeneralDirector" },
                    { new Guid("002516ef-9bc6-432c-8b3b-d221861640ee"), "المحافظ", "Governor", "Governor" },
                    { new Guid("fc5886ee-d81c-4e83-bb5a-bf939f867020"), "نائب المحافظ", "Deputy Governor", "DeputyGovernorJobOffer" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("002516ef-9bc6-432c-8b3b-d221861640ee"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("2caff438-4fed-4907-a6fc-f4e3396d17de"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("8a54485f-26bd-4fea-9249-bbabba73c53b"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("a837042f-aaf1-457e-8643-e92edf41783b"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b1bced69-2ffc-4dee-9ea2-012cf74bae5b"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("fc5886ee-d81c-4e83-bb5a-bf939f867020"));
        }
    }
}
