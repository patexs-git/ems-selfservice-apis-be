using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class It_Special_Handover_OnBoarding : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HandoverChecklistConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    TaskNameEn = table.Column<string>(nullable: true),
                    TaskNameAr = table.Column<string>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HandoverChecklistConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ITReceiveRequestConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CaseCategoryNameEn = table.Column<string>(nullable: true),
                    CaseCategoryNameAr = table.Column<string>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ITReceiveRequestConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OnboardingChecklistConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    TaskNameEn = table.Column<string>(nullable: true),
                    TaskNameAr = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OnboardingChecklistConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SpecialCaseScoringConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false, defaultValueSql: "NEWID()"),
                    CaseCategoryNameEn = table.Column<string>(nullable: true),
                    CaseCategoryNameAr = table.Column<string>(nullable: true),
                    Score = table.Column<int>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpecialCaseScoringConfigurations", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HandoverChecklistConfigurations");

            migrationBuilder.DropTable(
                name: "ITReceiveRequestConfigurations");

            migrationBuilder.DropTable(
                name: "OnboardingChecklistConfigurations");

            migrationBuilder.DropTable(
                name: "SpecialCaseScoringConfigurations");
        }
    }
}
