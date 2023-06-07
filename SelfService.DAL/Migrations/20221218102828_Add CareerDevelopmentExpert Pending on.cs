using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddCareerDevelopmentExpertPendingon : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("391dfb30-943b-463e-85db-b113c6de53e2"), "خبير التطور الوظيفي والمواهب ", "Career & Development Expert", "CareerDevelopmentExpert" },
                    { new Guid("ce0b6655-b700-4dbb-8e3c-6ed07ff4ebaa"), "مدير إدارة التطور الوظيفي والمواهب ", "Career & Talent Development Director", "CareerDevelopmentDirector" },
                    { new Guid("713d26be-fd09-4776-8668-886831bfedb6"), "مدير عام المواهب والأداء الوظيفي ", "Talent & Performance General Manager", "TalentPerformanceGeneralManager" },
                    { new Guid("4f1c0834-893d-4dad-a656-a30c80caa54d"), "مشرفي التحقيقات", "Investigation supervisors", "InvestigationSupervisors" },
                    { new Guid("ed3cef99-da30-49d5-9320-49400cb5e335"), "محققي البلاغات", "Report Investigators", "ReportInvestigators" },
                    { new Guid("53ea6429-aa1a-4564-b4de-bdbda583d610"), "مدير قسم البلاغات", "Director of Communications Department", "DirectorOfCommunicationsDepartment" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("391dfb30-943b-463e-85db-b113c6de53e2"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("4f1c0834-893d-4dad-a656-a30c80caa54d"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("53ea6429-aa1a-4564-b4de-bdbda583d610"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("713d26be-fd09-4776-8668-886831bfedb6"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ce0b6655-b700-4dbb-8e3c-6ed07ff4ebaa"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("ed3cef99-da30-49d5-9320-49400cb5e335"));
        }
    }
}
