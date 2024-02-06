using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class attachmentsforseizureupdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContainProhibitedItemsText",
                table: "SeizureRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExternalOfficerInformation",
                table: "SeizureRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MainViolationTypeText",
                table: "SeizureRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PositiveForensicChemicalReport",
                table: "SeizureRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestOrder",
                table: "SeizureRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SadadConfirmationAttachment",
                table: "SeizureRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondaryViolationTypeText",
                table: "SeizureRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SeizureCategoryText",
                table: "SeizureRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SeizureRecordAttachments",
                table: "SeizureRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SellingInvoice",
                table: "SeizureRequest",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SeizureMainCategoryText",
                table: "SeizureCategory",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SeizureSubCategoryText",
                table: "SeizureCategory",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RoleInSeizureText",
                table: "InsideOfficer",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContainProhibitedItemsText",
                table: "SeizureRequest");

            migrationBuilder.DropColumn(
                name: "ExternalOfficerInformation",
                table: "SeizureRequest");

            migrationBuilder.DropColumn(
                name: "MainViolationTypeText",
                table: "SeizureRequest");

            migrationBuilder.DropColumn(
                name: "PositiveForensicChemicalReport",
                table: "SeizureRequest");

            migrationBuilder.DropColumn(
                name: "RequestOrder",
                table: "SeizureRequest");

            migrationBuilder.DropColumn(
                name: "SadadConfirmationAttachment",
                table: "SeizureRequest");

            migrationBuilder.DropColumn(
                name: "SecondaryViolationTypeText",
                table: "SeizureRequest");

            migrationBuilder.DropColumn(
                name: "SeizureCategoryText",
                table: "SeizureRequest");

            migrationBuilder.DropColumn(
                name: "SeizureRecordAttachments",
                table: "SeizureRequest");

            migrationBuilder.DropColumn(
                name: "SellingInvoice",
                table: "SeizureRequest");

            migrationBuilder.DropColumn(
                name: "SeizureMainCategoryText",
                table: "SeizureCategory");

            migrationBuilder.DropColumn(
                name: "SeizureSubCategoryText",
                table: "SeizureCategory");

            migrationBuilder.DropColumn(
                name: "RoleInSeizureText",
                table: "InsideOfficer");
        }
    }
}
