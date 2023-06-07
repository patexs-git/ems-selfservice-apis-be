using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddConsultationTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Consultations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false, defaultValueSql: "NEWID()"),
                    RequestId = table.Column<Guid>(nullable: false),
                    Question = table.Column<string>(nullable: true),
                    QuestionAttachments = table.Column<string>(nullable: true),
                    AskedByNameEn = table.Column<string>(nullable: true),
                    AskedByNameAr = table.Column<string>(nullable: true),
                    AskedByJobTitleAr = table.Column<string>(nullable: true),
                    AskedByJobTitleEn = table.Column<string>(nullable: true),
                    AskedByDepartmentNameEn = table.Column<string>(nullable: true),
                    AskedByDepartmentNameAr = table.Column<string>(nullable: true),
                    AskedByPersonId = table.Column<string>(nullable: true),
                    CreatedByUserId = table.Column<string>(nullable: true),
                    QuestionDate = table.Column<DateTime>(nullable: true),
                    ConsultantEmail = table.Column<string>(nullable: true),
                    Answer = table.Column<string>(nullable: true),
                    AnswerAttachments = table.Column<string>(nullable: true),
                    AnsweredByNameEn = table.Column<string>(nullable: true),
                    AnsweredByNameAr = table.Column<string>(nullable: true),
                    AnsweredByJobTitleAr = table.Column<string>(nullable: true),
                    AnsweredByJobTitleEn = table.Column<string>(nullable: true),
                    AnsweredDepartmentNameEn = table.Column<string>(nullable: true),
                    AnsweredDepartmentNameAr = table.Column<string>(nullable: true),
                    AnsweredByPersonId = table.Column<string>(nullable: true),
                    ModifiedByUserId = table.Column<string>(nullable: true),
                    AnswerDate = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consultations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Consultations_Requests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "Requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Consultations_RequestId",
                table: "Consultations",
                column: "RequestId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Consultations");
        }
    }
}
