using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class addTblsConfigrationsForCompensations31May : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DistantLocationConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    LocationCode = table.Column<string>(nullable: true),
                    LocationAR = table.Column<string>(nullable: true),
                    LocationEN = table.Column<string>(nullable: true),
                    PositionCode = table.Column<string>(nullable: true),
                    PositionEN = table.Column<string>(nullable: true),
                    PositionAR = table.Column<string>(nullable: true),
                    Discription = table.Column<string>(nullable: true),
                    Percentage = table.Column<int>(nullable: true),
                    MinSalary = table.Column<float>(nullable: true),
                    MaxsSlary = table.Column<float>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DistantLocationConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FieldPortAllowanceConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Percentage = table.Column<int>(nullable: true),
                    MinSalary = table.Column<float>(nullable: true),
                    MaxsSlary = table.Column<float>(nullable: true),
                    LocationCode = table.Column<string>(nullable: true),
                    LocationAR = table.Column<string>(nullable: true),
                    LocationEN = table.Column<string>(nullable: true),
                    PositionCode = table.Column<string>(nullable: true),
                    PositionEN = table.Column<string>(nullable: true),
                    PositionAR = table.Column<string>(nullable: true),
                    Discription = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FieldPortAllowanceConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HousingConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Percentage = table.Column<int>(nullable: true),
                    MinSalary = table.Column<float>(nullable: true),
                    MaxsSlary = table.Column<float>(nullable: true),
                    LocationCode = table.Column<string>(nullable: true),
                    LocationAR = table.Column<string>(nullable: true),
                    LocationEN = table.Column<string>(nullable: true),
                    PositionCode = table.Column<string>(nullable: true),
                    PositionEN = table.Column<string>(nullable: true),
                    PositionAR = table.Column<string>(nullable: true),
                    Discription = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HousingConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "K9Configurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Percentage = table.Column<int>(nullable: true),
                    MinSalary = table.Column<float>(nullable: true),
                    MaxsSlary = table.Column<float>(nullable: true),
                    LocationCode = table.Column<string>(nullable: true),
                    LocationAR = table.Column<string>(nullable: true),
                    LocationEN = table.Column<string>(nullable: true),
                    PositionCode = table.Column<string>(nullable: true),
                    PositionEN = table.Column<string>(nullable: true),
                    PositionAR = table.Column<string>(nullable: true),
                    Discription = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_K9Configurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RelocationConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Longitude = table.Column<float>(nullable: true),
                    Latitude = table.Column<float>(nullable: true),
                    Percentage = table.Column<int>(nullable: true),
                    MinSalary = table.Column<float>(nullable: true),
                    MaxsSlary = table.Column<float>(nullable: true),
                    LocationCode = table.Column<string>(nullable: true),
                    LocationAR = table.Column<string>(nullable: true),
                    LocationEN = table.Column<string>(nullable: true),
                    PositionCode = table.Column<string>(nullable: true),
                    PositionEN = table.Column<string>(nullable: true),
                    PositionAR = table.Column<string>(nullable: true),
                    Discription = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RelocationConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransportationConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Percentage = table.Column<int>(nullable: true),
                    MinSalary = table.Column<float>(nullable: true),
                    MaxsSlary = table.Column<float>(nullable: true),
                    LocationCode = table.Column<string>(nullable: true),
                    LocationAR = table.Column<string>(nullable: true),
                    LocationEN = table.Column<string>(nullable: true),
                    PositionCode = table.Column<string>(nullable: true),
                    PositionEN = table.Column<string>(nullable: true),
                    PositionAR = table.Column<string>(nullable: true),
                    Discription = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportationConfigurations", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DistantLocationConfigurations");

            migrationBuilder.DropTable(
                name: "FieldPortAllowanceConfigurations");

            migrationBuilder.DropTable(
                name: "HousingConfigurations");

            migrationBuilder.DropTable(
                name: "K9Configurations");

            migrationBuilder.DropTable(
                name: "RelocationConfigurations");

            migrationBuilder.DropTable(
                name: "TransportationConfigurations");
        }
    }
}
