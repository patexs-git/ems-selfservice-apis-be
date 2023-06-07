using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addpendingCodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("22684c84-dc60-408b-9048-a8a7a28c8df4"),
                column: "PendingOnCode",
                value: "LMSOfficer");

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("eec9237e-9d2d-426c-85ee-7263454e18d5"), "رئيس التدريب", "LMS Section Head", "lms_section_head" },
                    { new Guid("f1abc1c5-397b-485f-a05b-3a859ebf215f"), "مسؤول التدريب", "LMS Group", "LMSGroup" },
                    { new Guid("485590e9-ce78-4e68-8584-cc334869c766"), "محلل مشارك عمليات الأعمال", "Business process associate analyst", "BusinessProcessAssociateAnalyst" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("485590e9-ce78-4e68-8584-cc334869c766"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("eec9237e-9d2d-426c-85ee-7263454e18d5"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("f1abc1c5-397b-485f-a05b-3a859ebf215f"));

            migrationBuilder.UpdateData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("22684c84-dc60-408b-9048-a8a7a28c8df4"),
                column: "PendingOnCode",
                value: "lmsgroup");
        }
    }
}
