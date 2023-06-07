using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatejobInternalphase2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobVacancy_JobInterview_JobInterviewId",
                table: "JobVacancy");

            migrationBuilder.DropTable(
                name: "JobInterview");

            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_JobInterviewId",
                table: "JobVacancy");

            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_RequestId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "JobInterviewId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Level1",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Level1Type",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Level2",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Level2Type",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Level3",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Level3Type",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Level4",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Level4Type",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Level5",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Level5Type",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Level6",
                table: "JobVacancy");

            migrationBuilder.AddColumn<bool>(
                name: "Assessment",
                table: "JobVacancy",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentAR",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentEN",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DevisionId",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionIdAR",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DevisionIdEN",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDatePosting",
                table: "JobVacancy",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "GeneralDepartmentAR",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralDepartmentEN",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GeneralDepartmentId",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Interview",
                table: "JobVacancy",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "InterviewPanel",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReasonClose",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Recruiter",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectionAR",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SectionEN",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SectionId",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDatePosting",
                table: "JobVacancy",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "UnitAR",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitEN",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UnitId",
                table: "JobVacancy",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "IsAttachmentRequired", "IsCommentRequired", "IsFormValidateBeforeExecuteActionRequired", "IsLocalAction", "LabelAr", "LabelEn", "Name", "StyleCode" },
                values: new object[] { new Guid("799f0f04-9945-4f63-a43f-feb2dfca6863"), "PUBLISH", "تم نشر الطلب", "PUBLISH", "PRIMARY", false, false, false, false, "نشر", "PUBLISH", "PUBLISH", "GREEN" });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[] { new Guid("dd728325-6045-4d8c-a5d9-f4ded45028f2"), "النظام", "EMS Sytem", "EMSSytem" });

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_RequestId",
                table: "JobVacancy",
                column: "RequestId",
                unique: true,
                filter: "[RequestId] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_JobVacancy_RequestId",
                table: "JobVacancy");

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("799f0f04-9945-4f63-a43f-feb2dfca6863"));

            migrationBuilder.DeleteData(
                table: "RequestPendingOns",
                keyColumn: "Id",
                keyValue: new Guid("dd728325-6045-4d8c-a5d9-f4ded45028f2"));

            migrationBuilder.DropColumn(
                name: "Assessment",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "DepartmentAR",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "DepartmentEN",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "DevisionId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "DevisionIdAR",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "DevisionIdEN",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "EndDatePosting",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "GeneralDepartmentAR",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "GeneralDepartmentEN",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "GeneralDepartmentId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Interview",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "InterviewPanel",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "ReasonClose",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "Recruiter",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SectionAR",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SectionEN",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "SectionId",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "StartDatePosting",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "UnitAR",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "UnitEN",
                table: "JobVacancy");

            migrationBuilder.DropColumn(
                name: "UnitId",
                table: "JobVacancy");

            migrationBuilder.AddColumn<Guid>(
                name: "JobInterviewId",
                table: "JobVacancy",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Level1",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Level1Type",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Level2",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Level2Type",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Level3",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Level3Type",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Level4",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Level4Type",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Level5",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Level5Type",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Level6",
                table: "JobVacancy",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "JobInterview",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    Assessment = table.Column<bool>(type: "bit", nullable: false),
                    EndDatePosting = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Interview = table.Column<bool>(type: "bit", nullable: false),
                    InterviewPanel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReasonClose = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Recruiter = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDatePosting = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobInterview", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_JobInterviewId",
                table: "JobVacancy",
                column: "JobInterviewId");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_RequestId",
                table: "JobVacancy",
                column: "RequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancy_JobInterview_JobInterviewId",
                table: "JobVacancy",
                column: "JobInterviewId",
                principalTable: "JobInterview",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
