using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatejobapplication : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobApplication_JobApplicationCompensationData_JobApplicationCompensationDataId",
                table: "JobApplication");

            migrationBuilder.DropForeignKey(
                name: "FK_JobApplication_JobApplicationInterview_JobApplicationInterviewId",
                table: "JobApplication");

            migrationBuilder.DropForeignKey(
                name: "FK_JobApplication_JobApplicationStatus_JobApplicationStatusId",
                table: "JobApplication");

            migrationBuilder.DropForeignKey(
                name: "FK_JobApplication_JobVacancy_JobVacancyId",
                table: "JobApplication");

            migrationBuilder.DropForeignKey(
                name: "FK_JobApplication_RelativesDeclaration_RelativesDeclarationId",
                table: "JobApplication");

            migrationBuilder.DropTable(
                name: "JobApplicationStatus");

            migrationBuilder.DropIndex(
                name: "IX_JobApplication_JobApplicationCompensationDataId",
                table: "JobApplication");

            migrationBuilder.DropIndex(
                name: "IX_JobApplication_JobApplicationInterviewId",
                table: "JobApplication");

            migrationBuilder.DropIndex(
                name: "IX_JobApplication_JobApplicationStatusId",
                table: "JobApplication");

            migrationBuilder.DropIndex(
                name: "IX_JobApplication_RelativesDeclarationId",
                table: "JobApplication");

            migrationBuilder.DropIndex(
                name: "IX_JobApplication_RequestId",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "RelativeEmail",
                table: "RelativesDeclaration");

            migrationBuilder.DropColumn(
                name: "RelativeRelationShip",
                table: "RelativesDeclaration");

            migrationBuilder.DropColumn(
                name: "Attachment",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "CreatedByName",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "Employee",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "JobApplicationCompensationDataId",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "JobApplicationInterviewId",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "JobApplicationStatusId",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "ModifiedByName",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "RecruiterComment",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "RelativesDeclarationId",
                table: "JobApplication");

            migrationBuilder.RenameColumn(
                name: "Linkedinlink",
                table: "JobApplication",
                newName: "LinkedInLink");

            migrationBuilder.AddColumn<string>(
                name: "EmployeeEmail",
                table: "RelativesDeclaration",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeId",
                table: "RelativesDeclaration",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "JobApplicationId",
                table: "RelativesDeclaration",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RelativeRelationShipId",
                table: "RelativesDeclaration",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RelativeRelationShipName",
                table: "RelativesDeclaration",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "JobApplicationId",
                table: "JobApplicationInterview",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "JobApplicationId",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<double>(
                name: "TieBreakScoring",
                table: "JobApplication",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<double>(
                name: "SpecialCaseScoring",
                table: "JobApplication",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<Guid>(
                name: "JobVacancyId",
                table: "JobApplication",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<double>(
                name: "InternalJobScoring",
                table: "JobApplication",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<double>(
                name: "AssessmentResult",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Attachments",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Competency",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByNameAr",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByNameEn",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeName",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Experience",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralDepartment",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasRelatives",
                table: "JobApplication",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<double>(
                name: "InterviewResult",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobCode",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobGrade",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitleAr",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitleEn",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobVacancyRequestOrder",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationId",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationNameAr",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationNameEn",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Major",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedByUserId",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ProfileMatchingResult",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Qualification",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RecruiterReasoneForNotChoosing",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestOrder",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Sector",
                table: "JobApplication",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "GeneralSettingsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f985"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 17, 3, 6, 108, DateTimeKind.Local).AddTicks(947));

            migrationBuilder.UpdateData(
                table: "InterviewAssessmentWeightageConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 17, 3, 6, 107, DateTimeKind.Local).AddTicks(6335));

            migrationBuilder.UpdateData(
                table: "InterviewEvaluationTemplateConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f986"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 17, 3, 6, 108, DateTimeKind.Local).AddTicks(4658));

            migrationBuilder.UpdateData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f988"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 17, 3, 6, 108, DateTimeKind.Local).AddTicks(9865));

            migrationBuilder.InsertData(
                table: "RequestStatuses",
                columns: new[] { "Id", "NameAr", "NameEn", "ParentId", "StatusCode", "StatusColor" },
                values: new object[] { 19, "NotInitiated", "NotInitiated", null, "NotInitiated", "GRAY" });

            migrationBuilder.UpdateData(
                table: "SLARequirementsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 17, 3, 6, 109, DateTimeKind.Local).AddTicks(7925));

            migrationBuilder.UpdateData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 17, 3, 6, 106, DateTimeKind.Local).AddTicks(6595));

            migrationBuilder.UpdateData(
                table: "SmartJobMatchingNotificationsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 17, 3, 6, 109, DateTimeKind.Local).AddTicks(4270));

            migrationBuilder.UpdateData(
                table: "TieBreakCriteriaConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f882"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 29, 17, 3, 6, 107, DateTimeKind.Local).AddTicks(1554));

            migrationBuilder.CreateIndex(
                name: "IX_RelativesDeclaration_JobApplicationId",
                table: "RelativesDeclaration",
                column: "JobApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplicationInterview_JobApplicationId",
                table: "JobApplicationInterview",
                column: "JobApplicationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobApplicationCompensationData_JobApplicationId",
                table: "JobApplicationCompensationData",
                column: "JobApplicationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_RequestId",
                table: "JobApplication",
                column: "RequestId",
                unique: true,
                filter: "[RequestId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_JobApplication_JobVacancy_JobVacancyId",
                table: "JobApplication",
                column: "JobVacancyId",
                principalTable: "JobVacancy",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_JobApplicationCompensationData_JobApplication_JobApplicationId",
                table: "JobApplicationCompensationData",
                column: "JobApplicationId",
                principalTable: "JobApplication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_JobApplicationInterview_JobApplication_JobApplicationId",
                table: "JobApplicationInterview",
                column: "JobApplicationId",
                principalTable: "JobApplication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RelativesDeclaration_JobApplication_JobApplicationId",
                table: "RelativesDeclaration",
                column: "JobApplicationId",
                principalTable: "JobApplication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobApplication_JobVacancy_JobVacancyId",
                table: "JobApplication");

            migrationBuilder.DropForeignKey(
                name: "FK_JobApplicationCompensationData_JobApplication_JobApplicationId",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropForeignKey(
                name: "FK_JobApplicationInterview_JobApplication_JobApplicationId",
                table: "JobApplicationInterview");

            migrationBuilder.DropForeignKey(
                name: "FK_RelativesDeclaration_JobApplication_JobApplicationId",
                table: "RelativesDeclaration");

            migrationBuilder.DropIndex(
                name: "IX_RelativesDeclaration_JobApplicationId",
                table: "RelativesDeclaration");

            migrationBuilder.DropIndex(
                name: "IX_JobApplicationInterview_JobApplicationId",
                table: "JobApplicationInterview");

            migrationBuilder.DropIndex(
                name: "IX_JobApplicationCompensationData_JobApplicationId",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropIndex(
                name: "IX_JobApplication_RequestId",
                table: "JobApplication");

            migrationBuilder.DeleteData(
                table: "RequestStatuses",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DropColumn(
                name: "EmployeeEmail",
                table: "RelativesDeclaration");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "RelativesDeclaration");

            migrationBuilder.DropColumn(
                name: "JobApplicationId",
                table: "RelativesDeclaration");

            migrationBuilder.DropColumn(
                name: "RelativeRelationShipId",
                table: "RelativesDeclaration");

            migrationBuilder.DropColumn(
                name: "RelativeRelationShipName",
                table: "RelativesDeclaration");

            migrationBuilder.DropColumn(
                name: "JobApplicationId",
                table: "JobApplicationInterview");

            migrationBuilder.DropColumn(
                name: "JobApplicationId",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "AssessmentResult",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "Attachments",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "Competency",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "CreatedByNameAr",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "CreatedByNameEn",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "EmployeeName",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "Experience",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "GeneralDepartment",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "HasRelatives",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "InterviewResult",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "JobCode",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "JobGrade",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "JobTitleAr",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "JobTitleEn",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "JobVacancyRequestOrder",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "LocationNameAr",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "LocationNameEn",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "Major",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "ModifiedByUserId",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "ProfileMatchingResult",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "Qualification",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "RecruiterReasoneForNotChoosing",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "RequestOrder",
                table: "JobApplication");

            migrationBuilder.DropColumn(
                name: "Sector",
                table: "JobApplication");

            migrationBuilder.RenameColumn(
                name: "LinkedInLink",
                table: "JobApplication",
                newName: "Linkedinlink");

            migrationBuilder.AddColumn<string>(
                name: "RelativeEmail",
                table: "RelativesDeclaration",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RelativeRelationShip",
                table: "RelativesDeclaration",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "TieBreakScoring",
                table: "JobApplication",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(double),
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "SpecialCaseScoring",
                table: "JobApplication",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(double),
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "JobVacancyId",
                table: "JobApplication",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AlterColumn<decimal>(
                name: "InternalJobScoring",
                table: "JobApplication",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(double),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Attachment",
                table: "JobApplication",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "JobApplication",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByName",
                table: "JobApplication",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Employee",
                table: "JobApplication",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "JobApplicationCompensationDataId",
                table: "JobApplication",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "JobApplicationInterviewId",
                table: "JobApplication",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "JobApplicationStatusId",
                table: "JobApplication",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "JobApplication",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedByName",
                table: "JobApplication",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RecruiterComment",
                table: "JobApplication",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RelativesDeclarationId",
                table: "JobApplication",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "JobApplicationStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusColor = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobApplicationStatus", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "GeneralSettingsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f985"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 19, 13, 8, 391, DateTimeKind.Local).AddTicks(3198));

            migrationBuilder.UpdateData(
                table: "InterviewAssessmentWeightageConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f984"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 19, 13, 8, 390, DateTimeKind.Local).AddTicks(9343));

            migrationBuilder.UpdateData(
                table: "InterviewEvaluationTemplateConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f986"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 19, 13, 8, 391, DateTimeKind.Local).AddTicks(6449));

            migrationBuilder.InsertData(
                table: "JobApplicationStatus",
                columns: new[] { "Id", "NameAr", "NameEn", "StatusCode", "StatusColor" },
                values: new object[,]
                {
                    { 1, "NotInitiated", "NotInitiated", "NotInitiated", "GRAY" },
                    { 2, "Rejected", "Rejected", "Rejected", "RED" }
                });

            migrationBuilder.UpdateData(
                table: "ParamAppliedDuringSmartMatchJobConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f988"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 19, 13, 8, 392, DateTimeKind.Local).AddTicks(763));

            migrationBuilder.UpdateData(
                table: "SLARequirementsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 19, 13, 8, 392, DateTimeKind.Local).AddTicks(7239));

            migrationBuilder.UpdateData(
                table: "ScoringEngineConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f989"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 19, 13, 8, 390, DateTimeKind.Local).AddTicks(1681));

            migrationBuilder.UpdateData(
                table: "SmartJobMatchingNotificationsConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f999"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 19, 13, 8, 392, DateTimeKind.Local).AddTicks(4068));

            migrationBuilder.UpdateData(
                table: "TieBreakCriteriaConfigurations",
                keyColumn: "Id",
                keyValue: new Guid("0faf71ed-b44d-4d14-b760-8cfada91f882"),
                column: "CreatedDate",
                value: new DateTime(2023, 1, 22, 19, 13, 8, 390, DateTimeKind.Local).AddTicks(5918));

            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_JobApplicationCompensationDataId",
                table: "JobApplication",
                column: "JobApplicationCompensationDataId");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_JobApplicationInterviewId",
                table: "JobApplication",
                column: "JobApplicationInterviewId");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_JobApplicationStatusId",
                table: "JobApplication",
                column: "JobApplicationStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_RelativesDeclarationId",
                table: "JobApplication",
                column: "RelativesDeclarationId");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_RequestId",
                table: "JobApplication",
                column: "RequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_JobApplication_JobApplicationCompensationData_JobApplicationCompensationDataId",
                table: "JobApplication",
                column: "JobApplicationCompensationDataId",
                principalTable: "JobApplicationCompensationData",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobApplication_JobApplicationInterview_JobApplicationInterviewId",
                table: "JobApplication",
                column: "JobApplicationInterviewId",
                principalTable: "JobApplicationInterview",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobApplication_JobApplicationStatus_JobApplicationStatusId",
                table: "JobApplication",
                column: "JobApplicationStatusId",
                principalTable: "JobApplicationStatus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobApplication_JobVacancy_JobVacancyId",
                table: "JobApplication",
                column: "JobVacancyId",
                principalTable: "JobVacancy",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobApplication_RelativesDeclaration_RelativesDeclarationId",
                table: "JobApplication",
                column: "RelativesDeclarationId",
                principalTable: "RelativesDeclaration",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
