using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addseizurerequesthistory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BPMActiveTask",
                table: "SeizureRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedRewardsNote",
                table: "SeizureRequest",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SeizureRequestHistory",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RequestId = table.Column<Guid>(nullable: false),
                    userName = table.Column<string>(nullable: true),
                    Action = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeizureRequestHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SeizureRequestHistory_SeizureRequest_RequestId",
                        column: x => x.RequestId,
                        principalTable: "SeizureRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SeizureUsersRole",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    UserName = table.Column<string>(nullable: true),
                    SeizureRole = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeizureUsersRole", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SeizureRequestHistory_RequestId",
                table: "SeizureRequestHistory",
                column: "RequestId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SeizureRequestHistory");

            migrationBuilder.DropTable(
                name: "SeizureUsersRole");

            migrationBuilder.DropColumn(
                name: "BPMActiveTask",
                table: "SeizureRequest");

            migrationBuilder.DropColumn(
                name: "UpdatedRewardsNote",
                table: "SeizureRequest");
        }
    }
}
