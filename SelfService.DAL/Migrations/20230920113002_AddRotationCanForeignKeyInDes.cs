using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddRotationCanForeignKeyInDes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EMSRotationCandidateDestinations_EMSRotationCandidates_Id",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropForeignKey(
                name: "FK_EMSRotationCandidates_EMSRotationCandidateDestinations_EMSRotationCandidateDestinationId",
                table: "EMSRotationCandidates");

            migrationBuilder.DropIndex(
                name: "IX_EMSRotationCandidates_EMSRotationCandidateDestinationId",
                table: "EMSRotationCandidates");

            migrationBuilder.DropColumn(
                name: "EMSRotationCandidateDestinationId",
                table: "EMSRotationCandidates");

            migrationBuilder.AddColumn<Guid>(
                name: "EMSRotationCandidateId",
                table: "EMSRotationCandidateDestinations",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EMSRotationCandidateDestinations_EMSRotationCandidateId",
                table: "EMSRotationCandidateDestinations",
                column: "EMSRotationCandidateId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_EMSRotationCandidateDestinations_EMSRotationCandidates_EMSRotationCandidateId",
                table: "EMSRotationCandidateDestinations",
                column: "EMSRotationCandidateId",
                principalTable: "EMSRotationCandidates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EMSRotationCandidateDestinations_EMSRotationCandidates_EMSRotationCandidateId",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropIndex(
                name: "IX_EMSRotationCandidateDestinations_EMSRotationCandidateId",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.DropColumn(
                name: "EMSRotationCandidateId",
                table: "EMSRotationCandidateDestinations");

            migrationBuilder.AddColumn<Guid>(
                name: "EMSRotationCandidateDestinationId",
                table: "EMSRotationCandidates",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EMSRotationCandidates_EMSRotationCandidateDestinationId",
                table: "EMSRotationCandidates",
                column: "EMSRotationCandidateDestinationId");

            migrationBuilder.AddForeignKey(
                name: "FK_EMSRotationCandidateDestinations_EMSRotationCandidates_Id",
                table: "EMSRotationCandidateDestinations",
                column: "Id",
                principalTable: "EMSRotationCandidates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EMSRotationCandidates_EMSRotationCandidateDestinations_EMSRotationCandidateDestinationId",
                table: "EMSRotationCandidates",
                column: "EMSRotationCandidateDestinationId",
                principalTable: "EMSRotationCandidateDestinations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
