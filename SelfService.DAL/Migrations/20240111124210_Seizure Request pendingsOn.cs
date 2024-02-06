using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class SeizureRequestpendingsOn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "SeizureRequest",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifidDate",
                table: "SeizureRequest",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589967"), "مدقق تطوير المواهب", "Talent Development Auditor", "TalentDevelopmentAuditor" },
                    { new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589963"), "مراجع تطوير المواهب", "Talent Development Reviewer", "TalentDevelopmentReviewer" },
                    { new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589964"), "مراجع الشئوون المالية", "Financial Affairs Auditor", "FinancialAffairsAuditor" },
                    { new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589965"), "مدير إدارة تطوير المواهب", "Talent Development Manager", "TalentDevelopmentManager" },
                    { new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589966"), "قائد فريق تطوير المواهب", "Talent Development Team Leader", "TalentDevelopmentTeamLeader" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_SeizureRequest_PendingOnId",
                table: "SeizureRequest",
                column: "PendingOnId");

            migrationBuilder.AddForeignKey(
                name: "FK_SeizureRequest_RequestPendingOns_PendingOnId",
                table: "SeizureRequest",
                column: "PendingOnId",
                principalTable: "RequestPendingOns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SeizureRequest_RequestPendingOns_PendingOnId",
                table: "SeizureRequest");

            migrationBuilder.DropIndex(
                name: "IX_SeizureRequest_PendingOnId",
                table: "SeizureRequest");

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589963"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589964"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589965"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589966"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("6d22d3c3-fae0-4d2d-8d65-52d91e589967"));

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "SeizureRequest");

            migrationBuilder.DropColumn(
                name: "ModifidDate",
                table: "SeizureRequest");
        }
    }
}
