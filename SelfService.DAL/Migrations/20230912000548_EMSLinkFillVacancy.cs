using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class EMSLinkFillVacancy : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EmsMobilityFillVacancyId",
                table: "EMSMobilityFillVacancyCandidates",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EMSMobilityFillVacancyCandidates_EmsMobilityFillVacancyId",
                table: "EMSMobilityFillVacancyCandidates",
                column: "EmsMobilityFillVacancyId");

            migrationBuilder.AddForeignKey(
                name: "FK_EMSMobilityFillVacancyCandidates_EMSMobilityFillVacancies_EmsMobilityFillVacancyId",
                table: "EMSMobilityFillVacancyCandidates",
                column: "EmsMobilityFillVacancyId",
                principalTable: "EMSMobilityFillVacancies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EMSMobilityFillVacancyCandidates_EMSMobilityFillVacancies_EmsMobilityFillVacancyId",
                table: "EMSMobilityFillVacancyCandidates");

            migrationBuilder.DropIndex(
                name: "IX_EMSMobilityFillVacancyCandidates_EmsMobilityFillVacancyId",
                table: "EMSMobilityFillVacancyCandidates");

            migrationBuilder.DropColumn(
                name: "EmsMobilityFillVacancyId",
                table: "EMSMobilityFillVacancyCandidates");
        }
    }
}
