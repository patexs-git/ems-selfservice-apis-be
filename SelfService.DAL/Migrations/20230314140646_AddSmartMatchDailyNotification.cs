using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddSmartMatchDailyNotification : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SmartMatchDailyNotification",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    EmployeeId = table.Column<Guid>(nullable: false),
                    JobVacancyId = table.Column<Guid>(nullable: false),
                    EmployeeEmail = table.Column<string>(nullable: true),
                    Details = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SmartMatchDailyNotification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SmartMatchDailyNotification_EmployeeProfile_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "EmployeeProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SmartMatchDailyNotification_JobVacancy_JobVacancyId",
                        column: x => x.JobVacancyId,
                        principalTable: "JobVacancy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SmartMatchNotificationHistory",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    EmployeeId = table.Column<Guid>(nullable: false),
                    JobVacancyId = table.Column<Guid>(nullable: false),
                    EmployeeEmail = table.Column<string>(nullable: true),
                    Details = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SmartMatchNotificationHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SmartMatchNotificationHistory_EmployeeProfile_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "EmployeeProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SmartMatchNotificationHistory_JobVacancy_JobVacancyId",
                        column: x => x.JobVacancyId,
                        principalTable: "JobVacancy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SmartMatchDailyNotification_EmployeeId",
                table: "SmartMatchDailyNotification",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_SmartMatchDailyNotification_JobVacancyId",
                table: "SmartMatchDailyNotification",
                column: "JobVacancyId");

            migrationBuilder.CreateIndex(
                name: "IX_SmartMatchNotificationHistory_EmployeeId",
                table: "SmartMatchNotificationHistory",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_SmartMatchNotificationHistory_JobVacancyId",
                table: "SmartMatchNotificationHistory",
                column: "JobVacancyId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SmartMatchDailyNotification");

            migrationBuilder.DropTable(
                name: "SmartMatchNotificationHistory");
        }
    }
}
