using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addnewpendingonforUEPLservice : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("6feb4c44-3e2c-4157-b6d4-c27055ded984"), "مدير وحدة التسجيل لأهلية الاسترداد", "Refund Eligibility Registration Unit Manager", "RegistrationUnitManager" },
                    { new Guid("13d5e617-a5c1-44aa-9755-e18de56a0d96"), "مدير قسم خدمات التسجيل والوسطاء", "Registration and Brokers Services Section Manager", "RegistrationSectionManager" },
                    { new Guid("4e466a54-cdff-4a11-9043-27f1a4b376dd"), "مدير دعم الخدمات والعمليات", "Services and Operations Support Director", "OperationsSupportDirector" },
                    { new Guid("b6e42e08-f5fd-4bd1-b2c1-ba22c2719ad3"), "مدير عام العمليات المركزية", "Central Operations General Manager", "OperationsGM" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("13d5e617-a5c1-44aa-9755-e18de56a0d96"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4e466a54-cdff-4a11-9043-27f1a4b376dd"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6feb4c44-3e2c-4157-b6d4-c27055ded984"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("b6e42e08-f5fd-4bd1-b2c1-ba22c2719ad3"));
        }
    }
}
