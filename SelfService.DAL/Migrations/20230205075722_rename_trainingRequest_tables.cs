using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class rename_trainingRequest_tables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Course_Competencies");

            migrationBuilder.DropTable(
                name: "CourseTrainingBudgets");

            migrationBuilder.DropTable(
                name: "Competencies");

            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "TrainingBudgets");

            migrationBuilder.DropTable(
                name: "DeliveryMethod");

            migrationBuilder.DropTable(
                name: "LocationType");

            migrationBuilder.CreateTable(
                name: "TR_Budgets",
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
                    Version = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TR_Budgets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TR_Competencies",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameAr = table.Column<string>(nullable: true),
                    NameEn = table.Column<string>(nullable: true),
                    Code = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TR_Competencies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TR_DeliveryMethod",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeliveryMethodAr = table.Column<string>(nullable: true),
                    DeliveryMethodEn = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TR_DeliveryMethod", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TR_LocationType",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationTypeAr = table.Column<string>(nullable: true),
                    LocationTypeEn = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TR_LocationType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TR_Courses",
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
                    Duration = table.Column<string>(nullable: true),
                    TotalDays = table.Column<string>(nullable: true),
                    Time = table.Column<string>(nullable: true),
                    CourseLocation = table.Column<string>(nullable: true),
                    ItemCode = table.Column<string>(nullable: true),
                    ClassCode = table.Column<string>(nullable: true),
                    VendorName = table.Column<string>(nullable: true),
                    CourseLanguage = table.Column<string>(nullable: true),
                    CourseEstimatedPrice = table.Column<float>(nullable: false),
                    LocationTypeId = table.Column<int>(nullable: false),
                    DeliveryMethodId = table.Column<int>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    isCustomCourse = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TR_Courses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TR_Courses_TR_DeliveryMethod_DeliveryMethodId",
                        column: x => x.DeliveryMethodId,
                        principalTable: "TR_DeliveryMethod",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TR_Courses_TR_LocationType_LocationTypeId",
                        column: x => x.LocationTypeId,
                        principalTable: "TR_LocationType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TR_Course_Competencies",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseId = table.Column<Guid>(nullable: false),
                    CompetenciesId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TR_Course_Competencies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TR_Course_Competencies_TR_Competencies_CompetenciesId",
                        column: x => x.CompetenciesId,
                        principalTable: "TR_Competencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TR_Course_Competencies_TR_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "TR_Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TR_CourseTrainingBudgets",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CourseId = table.Column<Guid>(nullable: false),
                    TrainingBudgetId = table.Column<Guid>(nullable: false),
                    RequestId = table.Column<string>(nullable: true),
                    TripEstimatedPrice = table.Column<float>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TR_CourseTrainingBudgets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TR_CourseTrainingBudgets_TR_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "TR_Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TR_CourseTrainingBudgets_TR_Budgets_TrainingBudgetId",
                        column: x => x.TrainingBudgetId,
                        principalTable: "TR_Budgets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TR_Course_Competencies_CompetenciesId",
                table: "TR_Course_Competencies",
                column: "CompetenciesId");

            migrationBuilder.CreateIndex(
                name: "IX_TR_Course_Competencies_CourseId",
                table: "TR_Course_Competencies",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_TR_Courses_DeliveryMethodId",
                table: "TR_Courses",
                column: "DeliveryMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_TR_Courses_LocationTypeId",
                table: "TR_Courses",
                column: "LocationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_TR_CourseTrainingBudgets_CourseId",
                table: "TR_CourseTrainingBudgets",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_TR_CourseTrainingBudgets_TrainingBudgetId",
                table: "TR_CourseTrainingBudgets",
                column: "TrainingBudgetId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TR_Course_Competencies");

            migrationBuilder.DropTable(
                name: "TR_CourseTrainingBudgets");

            migrationBuilder.DropTable(
                name: "TR_Competencies");

            migrationBuilder.DropTable(
                name: "TR_Courses");

            migrationBuilder.DropTable(
                name: "TR_Budgets");

            migrationBuilder.DropTable(
                name: "TR_DeliveryMethod");

            migrationBuilder.DropTable(
                name: "TR_LocationType");

            migrationBuilder.CreateTable(
                name: "Competencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Competencies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DeliveryMethod",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeliveryMethodAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeliveryMethodEn = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryMethod", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LocationType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationTypeAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocationTypeEn = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TrainingBudgets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Budget = table.Column<float>(type: "real", nullable: false),
                    BusinessUnit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConsumeBudget = table.Column<float>(type: "real", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Grade = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JobTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RemainingBudget = table.Column<float>(type: "real", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Version = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingBudgets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClassCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompetencyType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CourseDescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CourseDescriptionEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CourseEstimatedPrice = table.Column<float>(type: "real", nullable: false),
                    CourseLanguage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CourseLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CourseTitleAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CourseTitleEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeliveryMethodId = table.Column<int>(type: "int", nullable: false),
                    Duration = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ItemCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LearningObjectivesAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LearningObjectivesEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocationTypeId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Time = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalDays = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VendorName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    isCustomCourse = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Courses_DeliveryMethod_DeliveryMethodId",
                        column: x => x.DeliveryMethodId,
                        principalTable: "DeliveryMethod",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Courses_LocationType_LocationTypeId",
                        column: x => x.LocationTypeId,
                        principalTable: "LocationType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Course_Competencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompetenciesId = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Course_Competencies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Course_Competencies_Competencies_CompetenciesId",
                        column: x => x.CompetenciesId,
                        principalTable: "Competencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Course_Competencies_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CourseTrainingBudgets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CourseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrainingBudgetId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripEstimatedPrice = table.Column<float>(type: "real", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseTrainingBudgets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseTrainingBudgets_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CourseTrainingBudgets_TrainingBudgets_TrainingBudgetId",
                        column: x => x.TrainingBudgetId,
                        principalTable: "TrainingBudgets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Course_Competencies_CompetenciesId",
                table: "Course_Competencies",
                column: "CompetenciesId");

            migrationBuilder.CreateIndex(
                name: "IX_Course_Competencies_CourseId",
                table: "Course_Competencies",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_DeliveryMethodId",
                table: "Courses",
                column: "DeliveryMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_LocationTypeId",
                table: "Courses",
                column: "LocationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseTrainingBudgets_CourseId",
                table: "CourseTrainingBudgets",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseTrainingBudgets_TrainingBudgetId",
                table: "CourseTrainingBudgets",
                column: "TrainingBudgetId");
        }
    }
}
