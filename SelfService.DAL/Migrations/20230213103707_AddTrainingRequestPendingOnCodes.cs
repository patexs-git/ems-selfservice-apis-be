using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddTrainingRequestPendingOnCodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("bdc065e3-fe0a-4b52-a65b-2bc6f90fb6f9"), "مدير الاكاديمية", "Academy Director", "AcademyDirector" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("97e93135-1730-4e15-97ca-b292016ad0c5"), "اخصائي اكاديمية", "Academy Specialist", "AcademySpecialist" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("97e93135-1730-4e15-97ca-b292016ad0c5"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("bdc065e3-fe0a-4b52-a65b-2bc6f90fb6f9"));
        }
    }
}
