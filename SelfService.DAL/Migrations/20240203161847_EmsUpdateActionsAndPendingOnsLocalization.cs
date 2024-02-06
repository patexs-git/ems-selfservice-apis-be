using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EmsUpdateActionsAndPendingOnsLocalization : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MeetingId",
                table: "JobApplicationInterview",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("29209be5-164c-4af3-9624-628176b62680"),
                columns: new[] { "ActionTakenLabelAr", "ActionTakenLabelEn" },
                values: new object[] { "تمت معالجتها", "Processed" });

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3ad1b789-fe2e-4b0f-b3a0-85a47f9b1065"),
                columns: new[] { "ActionTakenLabelAr", "ActionTakenLabelEn" },
                values: new object[] { "تمت معالجتها", "Processed" });

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("5f45b52c-8b93-4bb9-a0e6-b0e09bf56090"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "تمت الاستشارة", "استشارة" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("490b22b4-ecab-4a71-a998-a8b5b2c8d7cd"),
                column: "NameAr",
                value: "المسح الأمني");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("66466cef-764b-4e52-916a-818fae15fe4b"),
                column: "NameAr",
                value: "مدير المكافآت الشاملة");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("bb916ef8-799a-4314-ac4e-4bb0e39dd754"),
                column: "NameAr",
                value: "فريق المكافآت الشاملة");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MeetingId",
                table: "JobApplicationInterview");

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("29209be5-164c-4af3-9624-628176b62680"),
                columns: new[] { "ActionTakenLabelAr", "ActionTakenLabelEn" },
                values: new object[] { "لائق", "Clear" });

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("3ad1b789-fe2e-4b0f-b3a0-85a47f9b1065"),
                columns: new[] { "ActionTakenLabelAr", "ActionTakenLabelEn" },
                values: new object[] { "غير لائق", "Not Clear" });

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("5f45b52c-8b93-4bb9-a0e6-b0e09bf56090"),
                columns: new[] { "ActionTakenLabelAr", "LabelAr" },
                values: new object[] { "تمت المشاورة", "مشاورة" });

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("490b22b4-ecab-4a71-a998-a8b5b2c8d7cd"),
                column: "NameAr",
                value: "وحدة التحري الأمني");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("66466cef-764b-4e52-916a-818fae15fe4b"),
                column: "NameAr",
                value: "مدير التعويضات");

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("bb916ef8-799a-4314-ac4e-4bb0e39dd754"),
                column: "NameAr",
                value: "فريق التعويضات");
        }
    }
}
