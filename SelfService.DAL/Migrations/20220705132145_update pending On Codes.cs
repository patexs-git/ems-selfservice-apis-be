using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatependingOnCodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("0d515337-d758-4622-86eb-91a21b97452a"),
                columns: new[] { "LabelEn", "Name", "StyleCode" },
                values: new object[] { "Assign", "Assign", "PURPLE" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("54abec50-809c-48c3-9547-6be932e075d0"), "فريق المواهب", "Talent and Performance Team", "TalentPerformanceTeam" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("5aec488a-4463-40c5-8910-35a1566911a0"), "المدير العام للمواهب", "Talent and Performance General Manager", "TalentPerformanceGM" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("54abec50-809c-48c3-9547-6be932e075d0"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("5aec488a-4463-40c5-8910-35a1566911a0"));

            migrationBuilder.UpdateData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("0d515337-d758-4622-86eb-91a21b97452a"),
                columns: new[] { "LabelEn", "Name", "StyleCode" },
                values: new object[] { "ASSIGN", "ASSIGN", "GREEN" });
        }
    }
}
