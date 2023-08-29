using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddEMSRotationFlowTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EMSRotationFlowId",
                table: "EmsRotationCandidatesOriginal",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "EMSRotationFlowId",
                table: "EmsRotationCandidatesDestintaion",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "EMSRotationFlows",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    EffectiveDate = table.Column<DateTime>(nullable: false),
                    RotationPeriodType = table.Column<int>(nullable: false),
                    RequestOrder = table.Column<string>(nullable: true),
                    RequestId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMSRotationFlows", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EMSRotationFlows_Requests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "Requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmsRotationCandidatesOriginal_EMSRotationFlowId",
                table: "EmsRotationCandidatesOriginal",
                column: "EMSRotationFlowId");

            migrationBuilder.CreateIndex(
                name: "IX_EmsRotationCandidatesDestintaion_EMSRotationFlowId",
                table: "EmsRotationCandidatesDestintaion",
                column: "EMSRotationFlowId");

            migrationBuilder.CreateIndex(
                name: "IX_EMSRotationFlows_RequestId",
                table: "EMSRotationFlows",
                column: "RequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmsRotationCandidatesDestintaion_EMSRotationFlows_EMSRotationFlowId",
                table: "EmsRotationCandidatesDestintaion",
                column: "EMSRotationFlowId",
                principalTable: "EMSRotationFlows",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmsRotationCandidatesOriginal_EMSRotationFlows_EMSRotationFlowId",
                table: "EmsRotationCandidatesOriginal",
                column: "EMSRotationFlowId",
                principalTable: "EMSRotationFlows",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmsRotationCandidatesDestintaion_EMSRotationFlows_EMSRotationFlowId",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropForeignKey(
                name: "FK_EmsRotationCandidatesOriginal_EMSRotationFlows_EMSRotationFlowId",
                table: "EmsRotationCandidatesOriginal");

            migrationBuilder.DropTable(
                name: "EMSRotationFlows");

            migrationBuilder.DropIndex(
                name: "IX_EmsRotationCandidatesOriginal_EMSRotationFlowId",
                table: "EmsRotationCandidatesOriginal");

            migrationBuilder.DropIndex(
                name: "IX_EmsRotationCandidatesDestintaion_EMSRotationFlowId",
                table: "EmsRotationCandidatesDestintaion");

            migrationBuilder.DropColumn(
                name: "EMSRotationFlowId",
                table: "EmsRotationCandidatesOriginal");

            migrationBuilder.DropColumn(
                name: "EMSRotationFlowId",
                table: "EmsRotationCandidatesDestintaion");
        }
    }
}
