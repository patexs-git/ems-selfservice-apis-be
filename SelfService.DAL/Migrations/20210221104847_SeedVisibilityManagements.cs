using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class SeedVisibilityManagements : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "VisibilityManagement",
                columns: new[] { "Id", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { "ErpSystem", "نظام ال ERP", "ERP System" },
                    { "Gender", "النوع", "Gender" },
                    { "Grade", "الدرجة", "Grade" },
                    { "Nationality", "الجنسية", "Nationality" },
                    { "Employee", "الموظفين", "Employee" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "VisibilityManagement",
                keyColumn: "Id",
                keyValue: "Employee");

            migrationBuilder.DeleteData(
                table: "VisibilityManagement",
                keyColumn: "Id",
                keyValue: "ErpSystem");

            migrationBuilder.DeleteData(
                table: "VisibilityManagement",
                keyColumn: "Id",
                keyValue: "Gender");

            migrationBuilder.DeleteData(
                table: "VisibilityManagement",
                keyColumn: "Id",
                keyValue: "Grade");

            migrationBuilder.DeleteData(
                table: "VisibilityManagement",
                keyColumn: "Id",
                keyValue: "Nationality");
        }
    }
}
