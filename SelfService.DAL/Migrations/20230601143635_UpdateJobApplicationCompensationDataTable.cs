using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class UpdateJobApplicationCompensationDataTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BasicSalary",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "DistantLocationAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "FieldPortAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "Grade",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "HousingAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "K9",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "Numberkilometer",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "ReasonForChange",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "TotalSalary",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "TransportationAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.AddColumn<float>(
                name: "FutureBasicSalary",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "FutureDistantLocationAllowance",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "FutureDomesticAllowance",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "FutureFieldPortAllowance",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<int>(
                name: "FutureGrade",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<float>(
                name: "FutureHousingAllowance",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "FutureK9",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "FutureReaLocationAllowance",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "FutureTotalSalary",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "FutureTransportationAllowance",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "KilosNumber",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "OldBasicSalary",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "OldDistantLocationAllowance",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "OldDomesticAllowance",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "OldFieldPortAllowance",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<int>(
                name: "OldGrade",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<float>(
                name: "OldHousingAllowance",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "OldK9",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "OldReaLocationAllowance",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "OldTotalSalary",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "OldTransportationAllowance",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "UpdatedFutureBasicSalary",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedFutureBasicSalaryResons",
                table: "JobApplicationCompensationData",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "UpdatedFutureDistantLocationAllowance",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedFutureDistantLocationAllowanceResons",
                table: "JobApplicationCompensationData",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "UpdatedFutureDomesticAllowance",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedFutureDomesticAllowanceResons",
                table: "JobApplicationCompensationData",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "UpdatedFutureFieldPortAllowance",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedFutureFieldPortAllowanceResons",
                table: "JobApplicationCompensationData",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "UpdatedFutureHousingAllowance",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedFutureHousingAllowanceResons",
                table: "JobApplicationCompensationData",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "UpdatedFutureK9",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedFutureK9Resons",
                table: "JobApplicationCompensationData",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "UpdatedFutureReaLocationAllowance",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedFutureReaLocationAllowanceResons",
                table: "JobApplicationCompensationData",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "UpdatedFutureTotalSalary",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "UpdatedFutureTransportationAllowance",
                table: "JobApplicationCompensationData",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedFutureTransportationAllowanceResons",
                table: "JobApplicationCompensationData",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FutureBasicSalary",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "FutureDistantLocationAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "FutureDomesticAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "FutureFieldPortAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "FutureGrade",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "FutureHousingAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "FutureK9",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "FutureReaLocationAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "FutureTotalSalary",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "FutureTransportationAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "KilosNumber",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "OldBasicSalary",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "OldDistantLocationAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "OldDomesticAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "OldFieldPortAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "OldGrade",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "OldHousingAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "OldK9",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "OldReaLocationAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "OldTotalSalary",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "OldTransportationAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "UpdatedFutureBasicSalary",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "UpdatedFutureBasicSalaryResons",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "UpdatedFutureDistantLocationAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "UpdatedFutureDistantLocationAllowanceResons",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "UpdatedFutureDomesticAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "UpdatedFutureDomesticAllowanceResons",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "UpdatedFutureFieldPortAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "UpdatedFutureFieldPortAllowanceResons",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "UpdatedFutureHousingAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "UpdatedFutureHousingAllowanceResons",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "UpdatedFutureK9",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "UpdatedFutureK9Resons",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "UpdatedFutureReaLocationAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "UpdatedFutureReaLocationAllowanceResons",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "UpdatedFutureTotalSalary",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "UpdatedFutureTransportationAllowance",
                table: "JobApplicationCompensationData");

            migrationBuilder.DropColumn(
                name: "UpdatedFutureTransportationAllowanceResons",
                table: "JobApplicationCompensationData");

            migrationBuilder.AddColumn<double>(
                name: "BasicSalary",
                table: "JobApplicationCompensationData",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "DistantLocationAllowance",
                table: "JobApplicationCompensationData",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "FieldPortAllowance",
                table: "JobApplicationCompensationData",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "Grade",
                table: "JobApplicationCompensationData",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "HousingAllowance",
                table: "JobApplicationCompensationData",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "K9",
                table: "JobApplicationCompensationData",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Numberkilometer",
                table: "JobApplicationCompensationData",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "ReasonForChange",
                table: "JobApplicationCompensationData",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TotalSalary",
                table: "JobApplicationCompensationData",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "TransportationAllowance",
                table: "JobApplicationCompensationData",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
