using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addtrainingbudgetcourseandtrainingbudgetcoursetables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CourseTitleAr = table.Column<string>(nullable: true),
                    CourseTitleEn = table.Column<string>(nullable: true),
                    CourseDescriptionAr = table.Column<string>(nullable: true),
                    CourseDescriptionEn = table.Column<string>(nullable: true),
                    LearningObjectivesAr = table.Column<string>(nullable: true),
                    LearningObjectivesEn = table.Column<string>(nullable: true),
                    StartDate = table.Column<DateTime>(nullable: false),
                    EndDate = table.Column<DateTime>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    TotalDays = table.Column<string>(nullable: true),
                    Time = table.Column<string>(nullable: true),
                    CourseLocation = table.Column<string>(nullable: true),
                    ClassCode = table.Column<string>(nullable: true),
                    VendorName = table.Column<string>(nullable: true),
                    LocationTypeEn = table.Column<string>(nullable: true),
                    LocationTypeAr = table.Column<string>(nullable: true),
                    isCustomCourse = table.Column<bool>(nullable: false),
                    CourseLanguage = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    CourseEstimatedPrice = table.Column<float>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TrainingBudgets",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    EmployeeID = table.Column<string>(nullable: true),
                    UserID = table.Column<string>(nullable: true),
                    EmployeeName = table.Column<string>(nullable: true),
                    BusinessUnit = table.Column<string>(nullable: true),
                    Grade = table.Column<string>(nullable: true),
                    JobTitle = table.Column<string>(nullable: true),
                    Budget = table.Column<float>(nullable: false),
                    RemainingBudget = table.Column<float>(nullable: false),
                    ConsumeBudget = table.Column<float>(nullable: false),
                    StartDate = table.Column<DateTime>(nullable: false),
                    EndDate = table.Column<DateTime>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    Department = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingBudgets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CourseTrainingBudgets",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CourseId = table.Column<string>(nullable: true),
                    BudgetId = table.Column<string>(nullable: true),
                    RequestId = table.Column<string>(nullable: true),
                    TripEstimatedPrice = table.Column<float>(nullable: false),
                    TrainingBudgetId = table.Column<Guid>(nullable: true),
                    CourseId1 = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseTrainingBudgets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseTrainingBudgets_Courses_CourseId1",
                        column: x => x.CourseId1,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CourseTrainingBudgets_TrainingBudgets_TrainingBudgetId",
                        column: x => x.TrainingBudgetId,
                        principalTable: "TrainingBudgets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CourseTrainingBudgets_CourseId1",
                table: "CourseTrainingBudgets",
                column: "CourseId1");

            migrationBuilder.CreateIndex(
                name: "IX_CourseTrainingBudgets_TrainingBudgetId",
                table: "CourseTrainingBudgets",
                column: "TrainingBudgetId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CourseTrainingBudgets");

            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "TrainingBudgets");
        }
    }
}
