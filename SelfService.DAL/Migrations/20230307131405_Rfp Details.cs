using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class RfpDetails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RfpDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RfpNumber = table.Column<string>(nullable: true),
                    PrNumber = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RfpDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PoDetail",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RfpId = table.Column<Guid>(nullable: false),
                    RfpNumber = table.Column<string>(nullable: true),
                    PoRequestNumber = table.Column<string>(nullable: true),
                    PoNumber = table.Column<string>(nullable: true),
                    Details = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PoDetail_RfpDetails_RfpId",
                        column: x => x.RfpId,
                        principalTable: "RfpDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PrDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RfpId = table.Column<Guid>(nullable: false),
                    RfpNumber = table.Column<string>(nullable: true),
                    PrNumber = table.Column<string>(nullable: true),
                    PrRequestNumber = table.Column<string>(nullable: true),
                    Details = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrDetails_RfpDetails_RfpId",
                        column: x => x.RfpId,
                        principalTable: "RfpDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PoDetail_RfpId",
                table: "PoDetail",
                column: "RfpId");

            migrationBuilder.CreateIndex(
                name: "IX_PrDetails_RfpId",
                table: "PrDetails",
                column: "RfpId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PoDetail");

            migrationBuilder.DropTable(
                name: "PrDetails");

            migrationBuilder.DropTable(
                name: "RfpDetails");
        }
    }
}
