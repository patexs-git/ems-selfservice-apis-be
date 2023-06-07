using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class internaljobPhase2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "JobApplicationCompensationData",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false, defaultValueSql: "NEWID()"),
                    BasicSalary = table.Column<double>(nullable: false),
                    TransportationAllowance = table.Column<double>(nullable: false),
                    HousingAllowance = table.Column<double>(nullable: false),
                    K9 = table.Column<double>(nullable: false),
                    FieldPortAllowance = table.Column<double>(nullable: false),
                    DistantLocationAllowance = table.Column<double>(nullable: false),
                    TotalSalary = table.Column<double>(nullable: false),
                    Grade = table.Column<int>(nullable: false),
                    ReasonForChange = table.Column<string>(nullable: true),
                    Numberkilometer = table.Column<double>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobApplicationCompensationData", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JobApplicationInterview",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false, defaultValueSql: "NEWID()"),
                    TimeInterview = table.Column<DateTime>(nullable: false),
                    UploadLink = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobApplicationInterview", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JobApplicationStatus",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameEn = table.Column<string>(nullable: true),
                    NameAr = table.Column<string>(nullable: true),
                    StatusCode = table.Column<string>(nullable: true),
                    StatusColor = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobApplicationStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JobInterview",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false, defaultValueSql: "NEWID()"),
                    StartDatePosting = table.Column<DateTime>(nullable: false),
                    EndDatePosting = table.Column<DateTime>(nullable: false),
                    Assessment = table.Column<bool>(nullable: false),
                    Interview = table.Column<bool>(nullable: false),
                    InterviewPanel = table.Column<string>(nullable: true),
                    Recruiter = table.Column<string>(nullable: true),
                    ReasonClose = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobInterview", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JobStatus",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameEn = table.Column<string>(nullable: true),
                    NameAr = table.Column<string>(nullable: true),
                    StatusCode = table.Column<string>(nullable: true),
                    StatusColor = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RelativesDeclaration",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false, defaultValueSql: "NEWID()"),
                    EmployeeName = table.Column<string>(nullable: true),
                    JobTitle = table.Column<string>(nullable: true),
                    Department = table.Column<string>(nullable: true),
                    RelativeRelationShip = table.Column<string>(nullable: true),
                    RelativeEmail = table.Column<string>(nullable: true),
                    Location = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RelativesDeclaration", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JobVacancy",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false, defaultValueSql: "NEWID()"),
                    Code = table.Column<string>(nullable: true),
                    Title = table.Column<string>(nullable: true),
                    StartDate = table.Column<DateTime>(nullable: false),
                    Company = table.Column<string>(nullable: true),
                    Competency = table.Column<string>(nullable: true),
                    JobfamilyId = table.Column<int>(nullable: true),
                    JobfamilyEN = table.Column<string>(nullable: true),
                    JobfamilyAR = table.Column<string>(nullable: true),
                    Yearsofexperience = table.Column<int>(nullable: false),
                    EducationLevelId = table.Column<int>(nullable: false),
                    EducationNameAR = table.Column<string>(nullable: true),
                    EducationNameEN = table.Column<string>(nullable: true),
                    Incumbent = table.Column<string>(nullable: true),
                    JobTitleId = table.Column<int>(nullable: true),
                    JobTitleEN = table.Column<string>(nullable: true),
                    JobTitleAR = table.Column<string>(nullable: true),
                    Employeeclass = table.Column<string>(nullable: true),
                    Grade = table.Column<int>(nullable: false),
                    FTE = table.Column<int>(nullable: false),
                    ToBeRecruited = table.Column<bool>(nullable: false),
                    Level1 = table.Column<string>(nullable: true),
                    Level1Type = table.Column<string>(nullable: true),
                    Level2 = table.Column<string>(nullable: true),
                    Level2Type = table.Column<string>(nullable: true),
                    Level3 = table.Column<string>(nullable: true),
                    Level3Type = table.Column<string>(nullable: true),
                    Level4 = table.Column<string>(nullable: true),
                    Level4Type = table.Column<string>(nullable: true),
                    Level5 = table.Column<string>(nullable: true),
                    Level5Type = table.Column<string>(nullable: true),
                    Costcentre = table.Column<string>(nullable: true),
                    MultipleIncumbentAllowed = table.Column<bool>(nullable: false),
                    BudgetedPosition = table.Column<bool>(nullable: false),
                    PositionCriticality = table.Column<string>(nullable: true),
                    StandardWeeklyHours = table.Column<int>(nullable: false),
                    CriticalityScore = table.Column<int>(nullable: false),
                    JobRequisition = table.Column<string>(nullable: true),
                    Notes = table.Column<string>(nullable: true),
                    Level6 = table.Column<string>(nullable: true),
                    Hirelevelposition = table.Column<string>(nullable: true),
                    Minsalary = table.Column<string>(nullable: true),
                    Maxsalary = table.Column<string>(nullable: true),
                    RegularOrTemporary = table.Column<int>(nullable: false),
                    Comment = table.Column<string>(nullable: true),
                    Discription = table.Column<string>(nullable: true),
                    HRBPEmail = table.Column<string>(nullable: true),
                    HiringMangerEmail = table.Column<string>(nullable: true),
                    LocationId = table.Column<int>(nullable: true),
                    LocationAR = table.Column<string>(nullable: true),
                    LocationEN = table.Column<string>(nullable: true),
                    SectorId = table.Column<int>(nullable: true),
                    SectorEN = table.Column<string>(nullable: true),
                    SectorAR = table.Column<string>(nullable: true),
                    RequestPendingOnId = table.Column<Guid>(nullable: true),
                    JobInterviewId = table.Column<Guid>(nullable: true),
                    RequestStatusId = table.Column<int>(nullable: true),
                    RequestOrder = table.Column<string>(nullable: true),
                    RequestId = table.Column<Guid>(nullable: true),
                    JobStatusId = table.Column<int>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobVacancy", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobVacancy_JobInterview_JobInterviewId",
                        column: x => x.JobInterviewId,
                        principalTable: "JobInterview",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobVacancy_JobStatus_JobStatusId",
                        column: x => x.JobStatusId,
                        principalTable: "JobStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobVacancy_Requests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "Requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobVacancy_RequestPendingOns_RequestPendingOnId",
                        column: x => x.RequestPendingOnId,
                        principalTable: "RequestPendingOns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobVacancy_RequestStatuses_RequestStatusId",
                        column: x => x.RequestStatusId,
                        principalTable: "RequestStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JobApplication",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false, defaultValueSql: "NEWID()"),
                    Employee = table.Column<string>(nullable: true),
                    Rank = table.Column<int>(nullable: false),
                    IsRecruiterSelected = table.Column<bool>(nullable: false),
                    RecruiterComment = table.Column<string>(nullable: true),
                    Attachment = table.Column<string>(nullable: true),
                    Linkedinlink = table.Column<string>(nullable: true),
                    IsMatching = table.Column<bool>(nullable: false),
                    InternalJobScoring = table.Column<decimal>(nullable: false),
                    SpecialCaseScoring = table.Column<decimal>(nullable: false),
                    TieBreakScoring = table.Column<decimal>(nullable: false),
                    RequestPendingOnId = table.Column<Guid>(nullable: true),
                    JobApplicationInterviewId = table.Column<Guid>(nullable: true),
                    JobApplicationStatusId = table.Column<int>(nullable: true),
                    RelativesDeclarationId = table.Column<Guid>(nullable: true),
                    RequestId = table.Column<Guid>(nullable: true),
                    RequestStatusId = table.Column<int>(nullable: true),
                    JobVacancyId = table.Column<Guid>(nullable: true),
                    JobApplicationCompensationDataId = table.Column<Guid>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobApplication", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobApplication_JobApplicationCompensationData_JobApplicationCompensationDataId",
                        column: x => x.JobApplicationCompensationDataId,
                        principalTable: "JobApplicationCompensationData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobApplication_JobApplicationInterview_JobApplicationInterviewId",
                        column: x => x.JobApplicationInterviewId,
                        principalTable: "JobApplicationInterview",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobApplication_JobApplicationStatus_JobApplicationStatusId",
                        column: x => x.JobApplicationStatusId,
                        principalTable: "JobApplicationStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobApplication_JobVacancy_JobVacancyId",
                        column: x => x.JobVacancyId,
                        principalTable: "JobVacancy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobApplication_RelativesDeclaration_RelativesDeclarationId",
                        column: x => x.RelativesDeclarationId,
                        principalTable: "RelativesDeclaration",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobApplication_Requests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "Requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobApplication_RequestPendingOns_RequestPendingOnId",
                        column: x => x.RequestPendingOnId,
                        principalTable: "RequestPendingOns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobApplication_RequestStatuses_RequestStatusId",
                        column: x => x.RequestStatusId,
                        principalTable: "RequestStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "JobApplicationStatus",
                columns: new[] { "Id", "NameAr", "NameEn", "StatusCode", "StatusColor" },
                values: new object[,]
                {
                    { 1, "NotInitiated", "NotInitiated", "NotInitiated", "GRAY" },
                    { 2, "Rejected", "Rejected", "Rejected", "RED" }
                });

            migrationBuilder.InsertData(
                table: "JobStatus",
                columns: new[] { "Id", "NameAr", "NameEn", "StatusCode", "StatusColor" },
                values: new object[,]
                {
                    { 1, "Open", "Open", "Open", "GRAY" },
                    { 2, "Pending", "Pending", "Pending", "GRAY" },
                    { 3, "Approval", "Approval", "Approval", "GRAY" },
                    { 4, "On hold", "On hold", "On hold", "GRAY" },
                    { 5, "Filled", "Filled", "Filled", "GRAY" },
                    { 6, "Cancelled", "Cancelled", "Cancelled", "GRAY" }
                });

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
                name: "IX_JobApplication_JobVacancyId",
                table: "JobApplication",
                column: "JobVacancyId");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_RelativesDeclarationId",
                table: "JobApplication",
                column: "RelativesDeclarationId");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_RequestId",
                table: "JobApplication",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_RequestPendingOnId",
                table: "JobApplication",
                column: "RequestPendingOnId");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_RequestStatusId",
                table: "JobApplication",
                column: "RequestStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_JobInterviewId",
                table: "JobVacancy",
                column: "JobInterviewId");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_JobStatusId",
                table: "JobVacancy",
                column: "JobStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_RequestId",
                table: "JobVacancy",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_RequestPendingOnId",
                table: "JobVacancy",
                column: "RequestPendingOnId");

            migrationBuilder.CreateIndex(
                name: "IX_JobVacancy_RequestStatusId",
                table: "JobVacancy",
                column: "RequestStatusId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobApplication");

            migrationBuilder.DropTable(
                name: "JobApplicationCompensationData");

            migrationBuilder.DropTable(
                name: "JobApplicationInterview");

            migrationBuilder.DropTable(
                name: "JobApplicationStatus");

            migrationBuilder.DropTable(
                name: "JobVacancy");

            migrationBuilder.DropTable(
                name: "RelativesDeclaration");

            migrationBuilder.DropTable(
                name: "JobInterview");

            migrationBuilder.DropTable(
                name: "JobStatus");
        }
    }
}
