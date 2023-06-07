using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class edittrainingRequestschemaaddhistorytables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Duration",
                table: "TR_Courses");

            migrationBuilder.AddColumn<string>(
                name: "CompetencyExternalCodes",
                table: "TR_Courses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "TR_Courses",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "TR_Courses",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "TR_Budgets",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "TR_Budgets",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "TR_Courses_History",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CourseTitleAr = table.Column<string>(nullable: true),
                    CourseTitleEn = table.Column<string>(nullable: true),
                    CourseDescriptionAr = table.Column<string>(nullable: true),
                    CourseDescriptionEn = table.Column<string>(nullable: true),
                    LearningObjectivesAr = table.Column<string>(nullable: true),
                    LearningObjectivesEn = table.Column<string>(nullable: true),
                    CompetencyType = table.Column<string>(nullable: true),
                    StartDate = table.Column<DateTime>(nullable: false),
                    EndDate = table.Column<DateTime>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    TotalDays = table.Column<string>(nullable: true),
                    Time = table.Column<string>(nullable: true),
                    CourseLocation = table.Column<string>(nullable: true),
                    ItemCode = table.Column<string>(nullable: true),
                    ClassCode = table.Column<string>(nullable: true),
                    VendorName = table.Column<string>(nullable: true),
                    CourseLanguage = table.Column<string>(nullable: true),
                    CourseEstimatedPrice = table.Column<float>(nullable: false),
                    LocationTypeAr = table.Column<string>(nullable: true),
                    LocationTypeEn = table.Column<string>(nullable: true),
                    DeliveryMethodAr = table.Column<string>(nullable: true),
                    DeliveryMethodEn = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    isCustomCourse = table.Column<bool>(nullable: false),
                    Round = table.Column<string>(nullable: true),
                    TargetedCompetencies1 = table.Column<string>(nullable: true),
                    TargetedCompetencies2 = table.Column<string>(nullable: true),
                    TargetedCompetencies3 = table.Column<string>(nullable: true),
                    TargetedCompetencies4 = table.Column<string>(nullable: true),
                    TargetedCompetencies5 = table.Column<string>(nullable: true),
                    TargetedCompetencies6 = table.Column<string>(nullable: true),
                    TargetedCompetencies7 = table.Column<string>(nullable: true),
                    TargetedCompetencies8 = table.Column<string>(nullable: true),
                    CompetencyExternalCodes = table.Column<string>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    UpdatedDate = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TR_Courses_History", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TR_Training_Budgets_History",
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
                    Department = table.Column<string>(nullable: true),
                    Version = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    UpdatedBy = table.Column<string>(nullable: true),
                    UpdatedDate = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TR_Training_Budgets_History", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TR_Courses_History");

            migrationBuilder.DropTable(
                name: "TR_Training_Budgets_History");

            migrationBuilder.DropColumn(
                name: "CompetencyExternalCodes",
                table: "TR_Courses");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "TR_Courses");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "TR_Courses");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "TR_Budgets");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "TR_Budgets");

            migrationBuilder.AddColumn<string>(
                name: "Duration",
                table: "TR_Courses",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
