using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class InterViewAndAssessmentResult : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "JobApplicationAssessmentResult",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false, defaultValueSql: "NEWID()"),
                    AssessmentResult = table.Column<double>(nullable: false),
                    Attachments = table.Column<string>(nullable: true),
                    JobApplicationId = table.Column<Guid>(nullable: false),
                    CreatedByUserId = table.Column<string>(nullable: true),
                    CreatedByNameEn = table.Column<string>(nullable: true),
                    CreatedByNameAr = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobApplicationAssessmentResult", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobApplicationAssessmentResult_JobApplication_JobApplicationId",
                        column: x => x.JobApplicationId,
                        principalTable: "JobApplication",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JobApplicationInterviewQuestionsResult",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false, defaultValueSql: "NEWID()"),
                    InterviewQuestionsDetails = table.Column<string>(nullable: true),
                    JobApplicationId = table.Column<Guid>(nullable: false),
                    CreatedByUserId = table.Column<string>(nullable: true),
                    CreatedByNameEn = table.Column<string>(nullable: true),
                    CreatedByNameAr = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobApplicationInterviewQuestionsResult", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobApplicationInterviewQuestionsResult_JobApplication_JobApplicationId",
                        column: x => x.JobApplicationId,
                        principalTable: "JobApplication",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[,]
                {
                    { new Guid("9e68349d-7e17-4477-85aa-6c9eabd3add4"), "SELECT", "تم الاختيار", "Selected", "PRIMARY", false, false, true, false, "اختيار", "Select", "Select", "GREEN" },
                    { new Guid("be066e79-81a6-4154-ac65-863107a41e06"), "SELECT", "تم تحديد مقابلة", "Interview setted", "PRIMARY", false, false, true, false, "تحديد مقابلة", "Set Interview", "Set Interview", "GREEN" }
                });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("1ec58bfc-dd7f-47f8-baaa-b714a6e9fd76"), "أعضاء المقابلة", "Interview Panel", "InterviewPanel" },
                    { new Guid("739b23c0-dae2-460f-b9aa-e927ef03b236"), "أكاديمية الزكاة", "Zatca Academy", "ZatcaAcademy" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobApplicationAssessmentResult_JobApplicationId",
                table: "JobApplicationAssessmentResult",
                column: "JobApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplicationInterviewQuestionsResult_JobApplicationId",
                table: "JobApplicationInterviewQuestionsResult",
                column: "JobApplicationId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobApplicationAssessmentResult");

            migrationBuilder.DropTable(
                name: "JobApplicationInterviewQuestionsResult");

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("9e68349d-7e17-4477-85aa-6c9eabd3add4"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("be066e79-81a6-4154-ac65-863107a41e06"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("1ec58bfc-dd7f-47f8-baaa-b714a6e9fd76"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("739b23c0-dae2-460f-b9aa-e927ef03b236"));
        }
    }
}
