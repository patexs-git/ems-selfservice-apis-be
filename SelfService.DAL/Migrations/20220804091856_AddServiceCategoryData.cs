using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddServiceCategoryData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ServiceCategories",
                columns: new[] { "Id", "CategoryId", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { new Guid("45937b28-cebe-49d6-b444-9abc09a9b5e6"), new Guid("0e8540cd-dba1-4ad9-a0b7-08d9fac39cee"), "العمليات", "Operations" },
                    { new Guid("5ab26dd2-6730-4c41-aa5f-77b1d09d273d"), new Guid("45e4f522-b48b-4a9d-9b22-08da40c3d048"), "الشؤون المالية والإدارية", "Finance & Administration" },
                    { new Guid("6c133ce7-b388-4ea3-b955-dbd7f13167a5"), new Guid("2a5e474f-b319-4f00-8908-6ea092668778"), "رأس المال البشري", "Human Capital" },
                    { new Guid("d0ae728e-3cb6-45a7-b311-c19f75ec93b5"), new Guid("f9eb1316-beb1-4c15-bf97-9013ef3f73d1"), "الأنظمة التقنية والرقمنة", "IT & Digitization" },
                    { new Guid("51645e0b-0283-4dca-b246-39e8f7bce6c3"), new Guid("3a6df886-226b-46be-9510-021874c1acbc"), "التواصل المؤسسي والتوعية", "Corporate Communications & awareness" },
                    { new Guid("0efccfa6-767f-4839-80fe-f4c9325ccb5f"), new Guid("e2ab428e-82d1-411c-8c06-369c095774b7"), "الحوكمة والامتثال", "Governance & Compliance" },
                    { new Guid("0afe8fea-4864-40f4-a566-f99adc4bb1bf"), new Guid("f5d1d563-cb57-47da-ac87-9570992458b7"), "العمليات", "Operations" },
                    { new Guid("b77544b1-842f-42fb-8119-2cfea59e4c5e"), new Guid("b1e684bb-09d3-490a-a303-421d5560f789"), "الاستراتيجية والتطوير", "Strategy & Development" },
                    { new Guid("a44acdda-2d33-47db-a3d0-a1b7667e8e38"), new Guid("119eb1b4-108c-4ab1-869e-9f43a08f06af"), "إدارة  المرافق", "Facilities Management" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: new Guid("0afe8fea-4864-40f4-a566-f99adc4bb1bf"));

            migrationBuilder.DeleteData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: new Guid("0efccfa6-767f-4839-80fe-f4c9325ccb5f"));

            migrationBuilder.DeleteData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: new Guid("45937b28-cebe-49d6-b444-9abc09a9b5e6"));

            migrationBuilder.DeleteData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: new Guid("51645e0b-0283-4dca-b246-39e8f7bce6c3"));

            migrationBuilder.DeleteData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: new Guid("5ab26dd2-6730-4c41-aa5f-77b1d09d273d"));

            migrationBuilder.DeleteData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: new Guid("6c133ce7-b388-4ea3-b955-dbd7f13167a5"));

            migrationBuilder.DeleteData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: new Guid("a44acdda-2d33-47db-a3d0-a1b7667e8e38"));

            migrationBuilder.DeleteData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: new Guid("b77544b1-842f-42fb-8119-2cfea59e4c5e"));

            migrationBuilder.DeleteData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: new Guid("d0ae728e-3cb6-45a7-b311-c19f75ec93b5"));
        }
    }
}
