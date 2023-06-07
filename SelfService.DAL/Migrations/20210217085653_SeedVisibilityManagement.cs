using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class SeedVisibilityManagement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "VisibilityManagement",
                columns: new[] { "Id", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { "gender", "النوع", "Gender" },
                    { "Nationality", "الجنسية", "Nationality" },
                    { "grade", "الدرجة", "Grade" },
                    { "erpSystem", "نظام ال ERP", "ERP System" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "VisibilityManagement",
                keyColumn: "Id",
                keyValue: "erpSystem");

            migrationBuilder.DeleteData(
                table: "VisibilityManagement",
                keyColumn: "Id",
                keyValue: "gender");

            migrationBuilder.DeleteData(
                table: "VisibilityManagement",
                keyColumn: "Id",
                keyValue: "grade");

            migrationBuilder.DeleteData(
                table: "VisibilityManagement",
                keyColumn: "Id",
                keyValue: "Nationality");
        }
    }
}
