using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class RemoveUnUsedPropertiesInRequestCommentAttachment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AttachmentDisplaySize",
                table: "RequestCommentAttachments");

            migrationBuilder.DropColumn(
                name: "AttachmentType",
                table: "RequestCommentAttachments");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "RequestCommentAttachments");

            migrationBuilder.DropColumn(
                name: "CreatedByName",
                table: "RequestCommentAttachments");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "RequestCommentAttachments");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "RequestCommentAttachments");

            migrationBuilder.DropColumn(
                name: "ModifiedByName",
                table: "RequestCommentAttachments");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "RequestCommentAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByDepartmentNameAr",
                table: "RequestCommentAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByDepartmentNameEn",
                table: "RequestCommentAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByEmail",
                table: "RequestCommentAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByEmpId",
                table: "RequestCommentAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByEmployeeNumber",
                table: "RequestCommentAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByJobTitleAr",
                table: "RequestCommentAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByJobTitleEn",
                table: "RequestCommentAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByNameAr",
                table: "RequestCommentAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByNameEn",
                table: "RequestCommentAttachments");

            migrationBuilder.DropColumn(
                name: "UploadedByPersonId",
                table: "RequestCommentAttachments");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "RequestCommentAttachments");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AttachmentDisplaySize",
                table: "RequestCommentAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AttachmentType",
                table: "RequestCommentAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "RequestCommentAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByName",
                table: "RequestCommentAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "RequestCommentAttachments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "RequestCommentAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedByName",
                table: "RequestCommentAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "RequestCommentAttachments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByDepartmentNameAr",
                table: "RequestCommentAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByDepartmentNameEn",
                table: "RequestCommentAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByEmail",
                table: "RequestCommentAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByEmpId",
                table: "RequestCommentAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByEmployeeNumber",
                table: "RequestCommentAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByJobTitleAr",
                table: "RequestCommentAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByJobTitleEn",
                table: "RequestCommentAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByNameAr",
                table: "RequestCommentAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByNameEn",
                table: "RequestCommentAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadedByPersonId",
                table: "RequestCommentAttachments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "RequestCommentAttachments",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
