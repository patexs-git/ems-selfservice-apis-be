using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddNewPendingOnCodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("267cf90b-d2fc-4e9a-88e4-d3005ef9f626"), "مدير الميناء", "Port Manager", "PortManager" },
                    { new Guid("6bd7b1d1-78cc-4c08-a4fc-1e0706625018"), "وكالة الشؤون الأمنية", "Security Affairs Agency", "SecurityAffairsAgency" },
                    { new Guid("48996643-1d33-4849-8501-f2ac63d8eca0"), "مدير القوى العاملة والتصميم والتخطيط", "Director of Workforce, Design and Planning", "DirectorWorkforceDesignPlanning" },
                    { new Guid("17e7da4d-7513-45cd-9e24-20e4ee7d70d6"), "مدير ادارة خدمات الموظفين", "Administration Manager of Employees Services", "AdminMngrEmpServices" },
                    { new Guid("52bd7a9c-d058-4d97-ab76-85ef55cf7ca1"), "نائب رأس المال البشري", "Deputy of Human Capital", "DeputyHumanCapital" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("17e7da4d-7513-45cd-9e24-20e4ee7d70d6"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("267cf90b-d2fc-4e9a-88e4-d3005ef9f626"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("48996643-1d33-4849-8501-f2ac63d8eca0"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("52bd7a9c-d058-4d97-ab76-85ef55cf7ca1"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6bd7b1d1-78cc-4c08-a4fc-1e0706625018"));
        }
    }
}
