using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class editschemafortrainingRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TR_Courses_TR_DeliveryMethod_DeliveryMethodId",
                table: "TR_Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_TR_Courses_TR_LocationType_LocationTypeId",
                table: "TR_Courses");

            migrationBuilder.DropTable(
                name: "TR_Course_Competencies");

            migrationBuilder.DropTable(
                name: "TR_DeliveryMethod");

            migrationBuilder.DropTable(
                name: "TR_LocationType");

            migrationBuilder.DropTable(
                name: "TR_Competencies");

            migrationBuilder.DropIndex(
                name: "IX_TR_Courses_DeliveryMethodId",
                table: "TR_Courses");

            migrationBuilder.DropIndex(
                name: "IX_TR_Courses_LocationTypeId",
                table: "TR_Courses");

            migrationBuilder.DropColumn(
                name: "DeliveryMethodId",
                table: "TR_Courses");

            migrationBuilder.DropColumn(
                name: "LocationTypeId",
                table: "TR_Courses");

            migrationBuilder.AddColumn<int>(
                name: "DeliveryMethodAr",
                table: "TR_Courses",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DeliveryMethodEn",
                table: "TR_Courses",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LocationTypeAr",
                table: "TR_Courses",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LocationTypeEn",
                table: "TR_Courses",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "TargetedCompetencies1",
                table: "TR_Courses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TargetedCompetencies2",
                table: "TR_Courses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TargetedCompetencies3",
                table: "TR_Courses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TargetedCompetencies4",
                table: "TR_Courses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TargetedCompetencies5",
                table: "TR_Courses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TargetedCompetencies6",
                table: "TR_Courses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TargetedCompetencies7",
                table: "TR_Courses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TargetedCompetencies8",
                table: "TR_Courses",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliveryMethodAr",
                table: "TR_Courses");

            migrationBuilder.DropColumn(
                name: "DeliveryMethodEn",
                table: "TR_Courses");

            migrationBuilder.DropColumn(
                name: "LocationTypeAr",
                table: "TR_Courses");

            migrationBuilder.DropColumn(
                name: "LocationTypeEn",
                table: "TR_Courses");

            migrationBuilder.DropColumn(
                name: "TargetedCompetencies1",
                table: "TR_Courses");

            migrationBuilder.DropColumn(
                name: "TargetedCompetencies2",
                table: "TR_Courses");

            migrationBuilder.DropColumn(
                name: "TargetedCompetencies3",
                table: "TR_Courses");

            migrationBuilder.DropColumn(
                name: "TargetedCompetencies4",
                table: "TR_Courses");

            migrationBuilder.DropColumn(
                name: "TargetedCompetencies5",
                table: "TR_Courses");

            migrationBuilder.DropColumn(
                name: "TargetedCompetencies6",
                table: "TR_Courses");

            migrationBuilder.DropColumn(
                name: "TargetedCompetencies7",
                table: "TR_Courses");

            migrationBuilder.DropColumn(
                name: "TargetedCompetencies8",
                table: "TR_Courses");

            migrationBuilder.AddColumn<int>(
                name: "DeliveryMethodId",
                table: "TR_Courses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LocationTypeId",
                table: "TR_Courses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "TR_Competencies",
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
                    table.PrimaryKey("PK_TR_Competencies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TR_DeliveryMethod",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeliveryMethodAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeliveryMethodEn = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TR_DeliveryMethod", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TR_LocationType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationTypeAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocationTypeEn = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TR_LocationType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TR_Course_Competencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompetenciesId = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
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

            migrationBuilder.CreateIndex(
                name: "IX_TR_Courses_DeliveryMethodId",
                table: "TR_Courses",
                column: "DeliveryMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_TR_Courses_LocationTypeId",
                table: "TR_Courses",
                column: "LocationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_TR_Course_Competencies_CompetenciesId",
                table: "TR_Course_Competencies",
                column: "CompetenciesId");

            migrationBuilder.CreateIndex(
                name: "IX_TR_Course_Competencies_CourseId",
                table: "TR_Course_Competencies",
                column: "CourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_TR_Courses_TR_DeliveryMethod_DeliveryMethodId",
                table: "TR_Courses",
                column: "DeliveryMethodId",
                principalTable: "TR_DeliveryMethod",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TR_Courses_TR_LocationType_LocationTypeId",
                table: "TR_Courses",
                column: "LocationTypeId",
                principalTable: "TR_LocationType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
