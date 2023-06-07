using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class updatetablesTrainingRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseTrainingBudgets_Courses_CourseId1",
                table: "CourseTrainingBudgets");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseTrainingBudgets_TrainingBudgets_TrainingBudgetId",
                table: "CourseTrainingBudgets");

            migrationBuilder.DropIndex(
                name: "IX_CourseTrainingBudgets_CourseId1",
                table: "CourseTrainingBudgets");

            migrationBuilder.DropColumn(
                name: "BudgetId",
                table: "CourseTrainingBudgets");

            migrationBuilder.DropColumn(
                name: "CourseId1",
                table: "CourseTrainingBudgets");

            migrationBuilder.DropColumn(
                name: "LocationTypeAr",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "LocationTypeEn",
                table: "Courses");

            migrationBuilder.AddColumn<string>(
                name: "Version",
                table: "TrainingBudgets",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "TrainingBudgetId",
                table: "CourseTrainingBudgets",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CourseId",
                table: "CourseTrainingBudgets",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CompetencyType",
                table: "Courses",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeliveryMethodId",
                table: "Courses",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Duration",
                table: "Courses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemCode",
                table: "Courses",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationTypeId",
                table: "Courses",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Competencies",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameAr = table.Column<string>(nullable: true),
                    NameEn = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Competencies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DeliveryMethod",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeliveryMethodAr = table.Column<string>(nullable: true),
                    DeliveryMethodEn = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryMethod", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LocationType",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationTypeAr = table.Column<string>(nullable: true),
                    LocationTypeEn = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Course_Competencies",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseId = table.Column<Guid>(nullable: false),
                    CompetenciesId = table.Column<int>(nullable: false)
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

            migrationBuilder.CreateIndex(
                name: "IX_CourseTrainingBudgets_CourseId",
                table: "CourseTrainingBudgets",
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
                name: "IX_Course_Competencies_CompetenciesId",
                table: "Course_Competencies",
                column: "CompetenciesId");

            migrationBuilder.CreateIndex(
                name: "IX_Course_Competencies_CourseId",
                table: "Course_Competencies",
                column: "CourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_DeliveryMethod_DeliveryMethodId",
                table: "Courses",
                column: "DeliveryMethodId",
                principalTable: "DeliveryMethod",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_LocationType_LocationTypeId",
                table: "Courses",
                column: "LocationTypeId",
                principalTable: "LocationType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseTrainingBudgets_Courses_CourseId",
                table: "CourseTrainingBudgets",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseTrainingBudgets_TrainingBudgets_TrainingBudgetId",
                table: "CourseTrainingBudgets",
                column: "TrainingBudgetId",
                principalTable: "TrainingBudgets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_DeliveryMethod_DeliveryMethodId",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_Courses_LocationType_LocationTypeId",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseTrainingBudgets_Courses_CourseId",
                table: "CourseTrainingBudgets");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseTrainingBudgets_TrainingBudgets_TrainingBudgetId",
                table: "CourseTrainingBudgets");

            migrationBuilder.DropTable(
                name: "Course_Competencies");

            migrationBuilder.DropTable(
                name: "DeliveryMethod");

            migrationBuilder.DropTable(
                name: "LocationType");

            migrationBuilder.DropTable(
                name: "Competencies");

            migrationBuilder.DropIndex(
                name: "IX_CourseTrainingBudgets_CourseId",
                table: "CourseTrainingBudgets");

            migrationBuilder.DropIndex(
                name: "IX_Courses_DeliveryMethodId",
                table: "Courses");

            migrationBuilder.DropIndex(
                name: "IX_Courses_LocationTypeId",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "Version",
                table: "TrainingBudgets");

            migrationBuilder.DropColumn(
                name: "CompetencyType",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "DeliveryMethodId",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "Duration",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "ItemCode",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "LocationTypeId",
                table: "Courses");

            migrationBuilder.AlterColumn<Guid>(
                name: "TrainingBudgetId",
                table: "CourseTrainingBudgets",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AlterColumn<string>(
                name: "CourseId",
                table: "CourseTrainingBudgets",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AddColumn<string>(
                name: "BudgetId",
                table: "CourseTrainingBudgets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CourseId1",
                table: "CourseTrainingBudgets",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationTypeAr",
                table: "Courses",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationTypeEn",
                table: "Courses",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CourseTrainingBudgets_CourseId1",
                table: "CourseTrainingBudgets",
                column: "CourseId1");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseTrainingBudgets_Courses_CourseId1",
                table: "CourseTrainingBudgets",
                column: "CourseId1",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseTrainingBudgets_TrainingBudgets_TrainingBudgetId",
                table: "CourseTrainingBudgets",
                column: "TrainingBudgetId",
                principalTable: "TrainingBudgets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
