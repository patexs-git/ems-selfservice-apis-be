using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SelfService.DAL.Migrations
{
    public partial class AddInitialModels : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "RequestSequence",
                startValue: 1000L);

            migrationBuilder.CreateSequence<int>(
                name: "StatusId",
                startValue: 0L);

            migrationBuilder.CreateSequence<int>(
                name: "SurveyNumber",
                startValue: 0L);

            migrationBuilder.CreateTable(
                name: "Actions",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(maxLength: 50, nullable: false),
                    LabelAr = table.Column<string>(maxLength: 255, nullable: false),
                    LabelEn = table.Column<string>(maxLength: 255, nullable: false),
                    ActionTakenLabelAr = table.Column<string>(maxLength: 255, nullable: true),
                    ActionTakenLabelEn = table.Column<string>(maxLength: 255, nullable: true),
                    StyleCode = table.Column<string>(nullable: true),
                    ButtonStyleCode = table.Column<string>(maxLength: 50, nullable: true),
                    ActionCode = table.Column<string>(nullable: true),
                    IsCommentRequired = table.Column<bool>(nullable: true),
                    IsFormValidateBeforeExecuteActionRequired = table.Column<bool>(nullable: true),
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
                    table.PrimaryKey("PK_Actions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ApproverRequestAllowance",
                columns: table => new
                {
                    RequestId = table.Column<string>(nullable: false),
                    UserId = table.Column<string>(nullable: false),
                    BpmTaskId = table.Column<string>(nullable: false),
                    Id = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApproverRequestAllowance", x => new { x.RequestId, x.UserId, x.BpmTaskId });
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    NameEn = table.Column<string>(maxLength: 255, nullable: false),
                    NameAr = table.Column<string>(maxLength: 255, nullable: true),
                    Image = table.Column<string>(nullable: true),
                    ParentId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Categories_Categories_ParentId",
                        column: x => x.ParentId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RequestActivityTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    NameAr = table.Column<string>(nullable: false),
                    NameEn = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestActivityTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RequestPendingOns",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    NameAr = table.Column<string>(nullable: false),
                    NameEn = table.Column<string>(nullable: false),
                    PendingOnCode = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestPendingOns", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RequestStatuses",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<int>(nullable: true),
                    NameEn = table.Column<string>(maxLength: 50, nullable: true),
                    NameAr = table.Column<string>(maxLength: 50, nullable: false),
                    StatusCode = table.Column<string>(nullable: true),
                    StatusColor = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestStatuses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RequestStatuses_RequestStatuses_ParentId",
                        column: x => x.ParentId,
                        principalTable: "RequestStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ServiceTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SurveysForms",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    FormEn = table.Column<string>(nullable: true),
                    FormAr = table.Column<string>(nullable: true),
                    ServiceId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SurveysForms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SurveysStatuses",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false, defaultValueSql: "NEXT VALUE FOR StatusId"),
                    NameEn = table.Column<string>(nullable: true),
                    NameAr = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SurveysStatuses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VisibilityManagement",
                columns: table => new
                {
                    Id = table.Column<string>(nullable: false),
                    NameEn = table.Column<string>(nullable: true),
                    NameAr = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisibilityManagement", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    NameEn = table.Column<string>(nullable: false),
                    FormCode = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    NameAr = table.Column<string>(nullable: false),
                    CategoryId = table.Column<Guid>(nullable: true),
                    BusinessServiceName = table.Column<string>(nullable: false),
                    ImageUrl = table.Column<string>(nullable: true),
                    DescriptionAr = table.Column<string>(nullable: true),
                    DescriptionEn = table.Column<string>(nullable: true),
                    OwnerJobTitleAr = table.Column<string>(nullable: true),
                    OwnerJobTitleEn = table.Column<string>(nullable: true),
                    OwnerPersonId = table.Column<string>(nullable: true),
                    OwnerEmail = table.Column<string>(nullable: true),
                    VariedSurveyCount = table.Column<int>(nullable: false),
                    TriggeredSurveyCount = table.Column<int>(nullable: false),
                    AllowSurvey = table.Column<bool>(nullable: false),
                    OwnerNameEn = table.Column<string>(nullable: true),
                    OwnerNameAr = table.Column<string>(nullable: true),
                    OwnerDepartmentNameEn = table.Column<string>(nullable: true),
                    OwnerDepartmentNameAr = table.Column<string>(nullable: true),
                    OwnerEmpId = table.Column<string>(nullable: true),
                    VersionNumber = table.Column<int>(nullable: true),
                    TermsAndConditionsAr = table.Column<string>(nullable: true),
                    TermsAndConditionsEn = table.Column<string>(nullable: true),
                    RequestSubmissionMobileVisibilityAndroid = table.Column<bool>(nullable: true),
                    RequestSubmissionMobileVisibilityIos = table.Column<bool>(nullable: true),
                    HasSubService = table.Column<bool>(nullable: false),
                    ImageUrlPng = table.Column<string>(nullable: true),
                    ParentId = table.Column<Guid>(nullable: false),
                    RequestsHistoryMobileVisibilityAndroid = table.Column<bool>(nullable: true),
                    RequestsHistoryMobileVisibilityIos = table.Column<bool>(nullable: true),
                    ServiceRequestPrefix = table.Column<string>(nullable: true),
                    AllowConcurrentRequests = table.Column<bool>(nullable: false),
                    SubmittedFromMobile = table.Column<bool>(nullable: false),
                    ViewFromMobile = table.Column<bool>(nullable: false),
                    HasMetaData = table.Column<bool>(nullable: false),
                    NotEngineService = table.Column<bool>(nullable: false),
                    ShowOrder = table.Column<int>(nullable: false),
                    ServiceTypeId = table.Column<Guid>(nullable: false),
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
                    table.PrimaryKey("PK_Services", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Services_Categories",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Services_ServiceTypes_ServiceTypeId",
                        column: x => x.ServiceTypeId,
                        principalTable: "ServiceTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Bookmarks",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ItemId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookmarks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookmark_Service",
                        column: x => x.ItemId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Requests",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false, defaultValueSql: "NEWID()"),
                    ServiceId = table.Column<Guid>(nullable: false),
                    RequestDate = table.Column<DateTime>(nullable: false),
                    UpdateRequestDate = table.Column<DateTime>(nullable: false),
                    StatusId = table.Column<int>(nullable: true),
                    SubmittedRowDataJson = table.Column<string>(nullable: false),
                    RequestNumber = table.Column<long>(nullable: true, defaultValueSql: "NEXT VALUE FOR RequestSequence"),
                    IsReceived = table.Column<bool>(nullable: true),
                    IsArchived = table.Column<bool>(nullable: true),
                    IsCompleted = table.Column<bool>(nullable: true),
                    RequestPendingOnId = table.Column<Guid>(nullable: true),
                    IsEditable = table.Column<bool>(nullable: true),
                    FormCode = table.Column<string>(nullable: true),
                    FormVersion = table.Column<int>(nullable: true),
                    IsWithdrawal = table.Column<bool>(nullable: true),
                    OnBehalf = table.Column<bool>(nullable: true),
                    CreatedByJobTitleAr = table.Column<string>(nullable: true),
                    CreatedByJobTitleEn = table.Column<string>(nullable: true),
                    CreatedByPersonId = table.Column<string>(nullable: true),
                    CreatedByEmail = table.Column<string>(nullable: true),
                    CreatedByNameEn = table.Column<string>(nullable: true),
                    CreatedByNameAr = table.Column<string>(nullable: true),
                    CreatedByDepartmentNameEn = table.Column<string>(nullable: true),
                    CreatedByDepartmentNameAr = table.Column<string>(nullable: true),
                    CreatedByEmpId = table.Column<string>(nullable: true),
                    CreatedByEmployeeNumber = table.Column<string>(nullable: true),
                    CreatedForJobTitleAr = table.Column<string>(nullable: true),
                    CreatedForJobTitleEn = table.Column<string>(nullable: true),
                    CreatedForPersonId = table.Column<string>(nullable: true),
                    CreatedForEmail = table.Column<string>(nullable: true),
                    CreatedForNameEn = table.Column<string>(nullable: true),
                    CreatedForNameAr = table.Column<string>(nullable: true),
                    CreatedForDepartmentNameEn = table.Column<string>(nullable: true),
                    CreatedForDepartmentNameAr = table.Column<string>(nullable: true),
                    CreatedForEmpId = table.Column<string>(nullable: true),
                    CreatedForEmployeeNumber = table.Column<string>(nullable: true),
                    RequestOrder = table.Column<string>(maxLength: 255, nullable: false),
                    ItRequestId = table.Column<string>(nullable: true),
                    ServiceVersionNumber = table.Column<int>(nullable: true),
                    UserId = table.Column<string>(nullable: true),
                    BpmProcessId = table.Column<Guid>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Requests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Request_Request",
                        column: x => x.RequestPendingOnId,
                        principalTable: "RequestPendingOns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Requests_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Requests_RequestStatuses_StatusId",
                        column: x => x.StatusId,
                        principalTable: "RequestStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ServiceMetaDataKeys",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ServiceId = table.Column<Guid>(nullable: false),
                    Key = table.Column<string>(nullable: true),
                    KeyCode = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceMetaDataKeys", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceMetaDataKeys_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ServiceVisibilityManagement",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceId = table.Column<Guid>(nullable: false),
                    VisibilityCode = table.Column<string>(nullable: false),
                    VisibilityValue = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceVisibilityManagement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceVisibilityManagement_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ServiceVisibilityManagement_VisibilityManagement_VisibilityCode",
                        column: x => x.VisibilityCode,
                        principalTable: "VisibilityManagement",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MetaData",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Key = table.Column<string>(nullable: true),
                    ValueAr = table.Column<string>(nullable: true),
                    ValueEn = table.Column<string>(nullable: true),
                    RequestId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MetaData", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MetaData_Requests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "Requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RequestActivities",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RequestActivityTypeId = table.Column<Guid>(nullable: false),
                    CreationDate = table.Column<DateTime>(nullable: false),
                    ActivityUserJobTitleAr = table.Column<string>(nullable: true),
                    ActivityUserJobTitleEn = table.Column<string>(nullable: true),
                    ActivityUserPersonId = table.Column<string>(nullable: true),
                    ActivityUserEmail = table.Column<string>(nullable: true),
                    ActivityUserNameEn = table.Column<string>(nullable: true),
                    ActivityUserNameAr = table.Column<string>(nullable: true),
                    ActivityUserDepartmentNameEn = table.Column<string>(nullable: true),
                    ActivityUserDepartmentNameAr = table.Column<string>(nullable: true),
                    ActivityUserEmpId = table.Column<string>(nullable: true),
                    ActivityEmployeeNumber = table.Column<string>(nullable: true),
                    RequestId = table.Column<Guid>(nullable: false),
                    ActivityTextAr = table.Column<string>(nullable: false),
                    ActivityTextEn = table.Column<string>(nullable: false),
                    UserId = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RequestActivity_RequestActivityType",
                        column: x => x.RequestActivityTypeId,
                        principalTable: "RequestActivityTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RequestActivity_Request",
                        column: x => x.RequestId,
                        principalTable: "Requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RequestAttachments",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Url = table.Column<string>(nullable: false),
                    FileName = table.Column<string>(nullable: false),
                    Extension = table.Column<string>(nullable: false),
                    Size = table.Column<decimal>(type: "decimal(18, 2)", nullable: false),
                    AttachmentDisplaySize = table.Column<string>(nullable: true),
                    RequestId = table.Column<Guid>(nullable: false),
                    UploadedByJobTitleAr = table.Column<string>(nullable: true),
                    UploadedByJobTitleEn = table.Column<string>(nullable: true),
                    UploadedByPersonId = table.Column<string>(nullable: true),
                    UploadedByEmail = table.Column<string>(nullable: true),
                    UploadedByNameEn = table.Column<string>(nullable: true),
                    UploadedByNameAr = table.Column<string>(nullable: true),
                    UploadedByDepartmentNameEn = table.Column<string>(nullable: true),
                    UploadedByDepartmentNameAr = table.Column<string>(nullable: true),
                    UploadedByEmpId = table.Column<string>(nullable: true),
                    UploadedByEmployeeNumber = table.Column<string>(nullable: true),
                    AttachmentType = table.Column<string>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    UploadedDate = table.Column<DateTime>(nullable: false),
                    IsSubmitted = table.Column<bool>(nullable: false),
                    UserId = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RequestAttachments_Requests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "Requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RequestComments",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RequestId = table.Column<Guid>(nullable: false),
                    Comment = table.Column<string>(nullable: false),
                    CommentedByJobTitleAr = table.Column<string>(nullable: true),
                    CommentedByJobTitleEn = table.Column<string>(nullable: true),
                    CommentedByPersonId = table.Column<string>(nullable: true),
                    CommentedByEmail = table.Column<string>(nullable: true),
                    CommentedByNameEn = table.Column<string>(nullable: true),
                    CommentedByNameAr = table.Column<string>(nullable: true),
                    CommentedByDepartmentNameEn = table.Column<string>(nullable: true),
                    CommentedByDepartmentNameAr = table.Column<string>(nullable: true),
                    CommentedByEmpId = table.Column<string>(nullable: true),
                    CommentedByEmployeeNumber = table.Column<string>(nullable: true),
                    UserId = table.Column<string>(nullable: true),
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
                    table.PrimaryKey("PK_RequestComments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RequestComments_Request",
                        column: x => x.RequestId,
                        principalTable: "Requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Surveys",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    SurveyId = table.Column<string>(nullable: true),
                    RequestId = table.Column<Guid>(nullable: true),
                    RequestOrder = table.Column<string>(nullable: true),
                    SurveyNumber = table.Column<long>(nullable: false, defaultValueSql: "NEXT VALUE FOR SurveyNumber"),
                    ServiceNameEn = table.Column<string>(nullable: true),
                    ServiceNameAr = table.Column<string>(nullable: true),
                    SendToEmail = table.Column<string>(nullable: true),
                    SendToNameEn = table.Column<string>(nullable: true),
                    SendToNameAr = table.Column<string>(nullable: true),
                    IsSubmitted = table.Column<bool>(nullable: false),
                    ServiceSurveyValue = table.Column<double>(nullable: false),
                    IjussorSurveyValue = table.Column<double>(nullable: false),
                    ExpiryDate = table.Column<DateTime>(nullable: false),
                    SubmittedSurveyEn = table.Column<string>(nullable: true),
                    SubmittedSurveyAr = table.Column<string>(nullable: true),
                    SurveyFormId = table.Column<Guid>(nullable: true),
                    StatusId = table.Column<int>(nullable: true),
                    IsSent = table.Column<bool>(nullable: false),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Surveys", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Survey_Requests",
                        column: x => x.RequestId,
                        principalTable: "Requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Survey_SurveyStatus",
                        column: x => x.StatusId,
                        principalTable: "SurveysStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Survey_SurveyForms",
                        column: x => x.SurveyFormId,
                        principalTable: "SurveysForms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false, defaultValueSql: "NEWID()"),
                    BpmTaskId = table.Column<string>(nullable: true),
                    TaskFormId = table.Column<Guid>(nullable: true),
                    BpmProcessId = table.Column<Guid>(nullable: true),
                    Comment = table.Column<string>(nullable: true),
                    IsCompleted = table.Column<bool>(nullable: false),
                    CompletionDate = table.Column<DateTime>(nullable: false),
                    TaskSubmittedRowDataJson = table.Column<string>(nullable: true),
                    TaskOnUserJobTitleAr = table.Column<string>(nullable: true),
                    TaskOnUserJobTitleEn = table.Column<string>(nullable: true),
                    TaskOnUserPersonId = table.Column<string>(nullable: true),
                    TaskOnUserEmail = table.Column<string>(nullable: true),
                    TaskOnUserDepartmentNameEn = table.Column<string>(nullable: true),
                    TaskOnUserDepartmentNameAr = table.Column<string>(nullable: true),
                    TaskOnUserEmpId = table.Column<string>(nullable: true),
                    TaskOnUserEmployeeNumber = table.Column<string>(nullable: true),
                    TaskOnUserNameEn = table.Column<string>(nullable: true),
                    TaskOnUserNameAr = table.Column<string>(nullable: true),
                    TaskOnUserMobileNumber = table.Column<string>(nullable: true),
                    IsQuickAction = table.Column<bool>(nullable: true),
                    HasAttachment = table.Column<bool>(nullable: true),
                    IsCompletedByUser = table.Column<bool>(nullable: true),
                    IsTaskDataAvailableNextTasks = table.Column<bool>(nullable: true),
                    ActionsMobileVisibility = table.Column<bool>(nullable: true),
                    IsAttachmentRequired = table.Column<bool>(nullable: true),
                    RequestId = table.Column<Guid>(nullable: false),
                    TakenActionId = table.Column<Guid>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tasks_Requests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "Requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Task_Action",
                        column: x => x.TakenActionId,
                        principalTable: "Actions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RequestCommentAttachments",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RequestCommentId = table.Column<Guid>(nullable: false),
                    Url = table.Column<string>(nullable: true),
                    FileName = table.Column<string>(nullable: true),
                    Extension = table.Column<string>(nullable: true),
                    Size = table.Column<decimal>(nullable: false),
                    AttachmentDisplaySize = table.Column<string>(nullable: true),
                    UploadedByJobTitleAr = table.Column<string>(nullable: true),
                    UploadedByJobTitleEn = table.Column<string>(nullable: true),
                    UploadedByPersonId = table.Column<string>(nullable: true),
                    UploadedByEmail = table.Column<string>(nullable: true),
                    UploadedByNameEn = table.Column<string>(nullable: true),
                    UploadedByNameAr = table.Column<string>(nullable: true),
                    UploadedByDepartmentNameEn = table.Column<string>(nullable: true),
                    UploadedByDepartmentNameAr = table.Column<string>(nullable: true),
                    UploadedByEmpId = table.Column<string>(nullable: true),
                    UploadedByEmployeeNumber = table.Column<string>(nullable: true),
                    AttachmentType = table.Column<string>(nullable: true),
                    UserId = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    CreatedById = table.Column<string>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedById = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestCommentAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RequestCommentAttachments_RequestComments_RequestCommentId",
                        column: x => x.RequestCommentId,
                        principalTable: "RequestComments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TaskActions",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    TaskId = table.Column<Guid>(nullable: false),
                    ActionId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskActions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskActions_Actions_ActionId",
                        column: x => x.ActionId,
                        principalTable: "Actions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TaskActions_Tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Tasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TaskAttachments",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    TaskId = table.Column<Guid>(nullable: false),
                    FileId = table.Column<Guid>(nullable: false),
                    Url = table.Column<string>(nullable: true),
                    FileName = table.Column<string>(nullable: true),
                    Extension = table.Column<string>(nullable: true),
                    Size = table.Column<string>(nullable: true),
                    AttachmentDisplaySize = table.Column<string>(nullable: true),
                    UploadedByJobTitleAr = table.Column<string>(nullable: true),
                    UploadedByJobTitleEn = table.Column<string>(nullable: true),
                    UploadedByPersonId = table.Column<string>(nullable: true),
                    UploadedByEmail = table.Column<string>(nullable: true),
                    UploadedByNameEn = table.Column<string>(nullable: true),
                    UploadedByNameAr = table.Column<string>(nullable: true),
                    UploadedByDepartmentNameEn = table.Column<string>(nullable: true),
                    UploadedByDepartmentNameAr = table.Column<string>(nullable: true),
                    UploadedByEmpId = table.Column<string>(nullable: true),
                    UploadedByEmployeeNumber = table.Column<string>(nullable: true),
                    AttachmentType = table.Column<string>(nullable: true),
                    UserId = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskAttachments_Tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Tasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "ActionCode", "ActionTakenLabelAr", "ActionTakenLabelEn", "ButtonStyleCode", "CreatedById", "CreatedByName", "CreatedDate", "IsCommentRequired", "IsDeleted", "IsFormValidateBeforeExecuteActionRequired", "LabelAr", "LabelEn", "ModifiedById", "ModifiedByName", "ModifiedDate", "Name", "StyleCode" },
                values: new object[,]
                {
                    { new Guid("8123b50c-9eda-4aca-8bec-29641d047e9c"), "AUTO_APPROVE", "تمت الموافقه التلقائيه", "Auto Approved", null, null, null, null, true, null, false, "موافقة تلقائية", "AutoApprove", null, null, null, "AutoApprove", "GREEN" },
                    { new Guid("febacc20-17cc-449c-ace5-da39545c6438"), "WEB_APPROVE", "تمت الموافقه", "Approved", "PRIMARY", null, null, null, false, null, true, "موافقه", "Approve", null, null, null, "WebApprove", "GREEN" },
                    { new Guid("bd531487-4dd9-4533-9a6b-14ec3115aba0"), "WEB_REJECT", "مرفوض", "Rejected", "SECONDARY", null, null, null, true, null, false, "رفض", "رفض", null, null, null, "WebReject", "RED" },
                    { new Guid("77737bda-6f80-4b06-94fe-303963e6655e"), "REJECT", "مرفوض", "Rejected", "SECONDARY", null, null, null, true, null, false, "رفض", "Reject", null, null, null, "Reject", "RED" },
                    { new Guid("7333610f-30be-4825-b1b3-6fa05c868388"), "REFUND", "تم اعتماد الملبغ", "Refunded", "PRIMARY", null, null, null, false, null, true, "اعتماد المبلغ", "Refund", null, null, null, "Refund", "GREEN" },
                    { new Guid("8550009a-f655-4c77-881d-d5e73d73e934"), "AUTO_REJECT", "تم الرفض تلقائيا", "Auto Rejected", null, null, null, null, true, null, false, "رفض تلقائي", "AutoReject", null, null, null, "AutoReject", "RED" },
                    { new Guid("5215fdc7-46ea-472c-a4f1-cd1aac6ab40d"), "SYSTEM_MESSAGE", "رسالة من النظام", "Message from the system", null, null, null, null, true, null, false, "رسالة من النظام", "SystemMessage", null, null, null, "SystemMessage", "ORANGE" },
                    { new Guid("284e67a2-49ac-4f83-b46b-2cbab93fb34f"), "ESCALATED", "تم  التصعيد", "Escalated", null, null, null, null, true, null, false, "تصعيد", "Escalation", null, null, null, "Escalation", "ORANGE" },
                    { new Guid("5fe8fa7f-5f62-4fa1-93e3-10d3c1e31d22"), "SLA_BREACH", "تعدت الوقت المسموح", "SLA Breached", null, null, null, null, true, null, false, "SLABreach", "SLABreach", null, null, null, "SLABreach", "ORANGE" },
                    { new Guid("8ccb301a-6ec2-4cf2-820b-b3fbda94b5bd"), "APPROVE", "تمت الموافقه", "Approved", "PRIMARY", null, null, null, false, null, true, "موافقة", "Approve", null, null, null, "Approve", "GREEN" },
                    { new Guid("7c352cb9-ebce-428a-b0a4-fb4490063f74"), "CONFIRM", "تم تاكيد الجاهزية", "Readiness Confirmed", "PRIMARY", null, null, null, false, null, true, "تاكيد الجاهزية", "Confirm Readiness", null, null, null, "Card Print", "GREEN" },
                    { new Guid("d8b0d0e3-aac6-4a24-9941-1aabc2564cea"), "APPROVE_NO_DATA", "تمت الموافقة", "Approved", "PRIMARY", null, null, null, false, null, false, "موافقة", "Approve", null, null, null, "ApproveWithoutData", "GREEN" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Image", "NameAr", "NameEn", "ParentId" },
                values: new object[] { new Guid("2a5e474f-b319-4f00-8908-6ea092668778"), null, "الموارد البشرية", "Human Resource", null });

            migrationBuilder.InsertData(
                table: "RequestActivityTypes",
                columns: new[] { "Id", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { new Guid("909beb2b-3cb6-459a-b399-cab5185becf3"), "رفع ملحقات", "Uploading Attachments" },
                    { new Guid("89a775d8-eb14-438d-a237-b125e84c427c"), "تغيير حالة", "ChangeStatus" },
                    { new Guid("6bd2e5a5-b749-4022-b20a-def164ee79c4"), "اتخذ أجراء", "TakeAction" },
                    { new Guid("c357f2c9-a773-4b98-87ad-221804633c42"), "تقديم الطلب", "Request Submission" },
                    { new Guid("90865b29-e850-4927-a592-2eee4a0d48b6"), "تعليق", "Comment" }
                });

            migrationBuilder.InsertData(
                table: "RequestPendingOns",
                columns: new[] { "Id", "NameAr", "NameEn", "PendingOnCode" },
                values: new object[,]
                {
                    { new Guid("6eea2d4b-8bbd-6545-bdec-0410111e23db"), "المدير المباشر", "Direct Manager", "DM" },
                    { new Guid("6eea7d4b-8bbd-7245-bdec-0410111e64db"), "فريق الموارد البشريه", "HR Team", "HR_TEAM" },
                    { new Guid("e2a8439b-b532-4486-8faa-806af74b0f51"), "فريق الماليات", "Payroll Team", "PAYROLL_TEAM" },
                    { new Guid("ce164ccf-3cd9-4c6d-bdd6-fe5d76f2cd3d"), "لا يوجد", "N/A", "NONE" },
                    { new Guid("cea19ff4-b741-4bbd-84a4-8dc4219bf765"), "إعداد البطاقة", "Card Preparation", "CARD_PRINT" }
                });

            migrationBuilder.InsertData(
                table: "RequestStatuses",
                columns: new[] { "Id", "NameAr", "NameEn", "ParentId", "StatusCode", "StatusColor" },
                values: new object[,]
                {
                    { 2, "قيد التنفيذ", "In Progress", null, "IN_PROGRESS", "ORANGE" },
                    { 1, "جديد", "New", null, "NEW", "GRAY" },
                    { 3, "تحت المراجعة", "Under Review", null, "UNDER_REVIEW", "ORANGE" },
                    { 4, "تم الانهاء", "Completed", null, "COMPLETED", "GREEN" },
                    { 5, "تم الرفض", "Rejected", null, "REJECTED", "RED" },
                    { 6, "تم القبول", "Approved", null, "APPROVED", "GREEN" },
                    { 7, "تم الرفض التلقائي", "Auto Rejected", null, "AUTO_REJECTED", "RED" },
                    { 8, "تم القبول التلقائي", "Auto Approved", null, "AUTO_APPROVED", "GREEN" }
                });

            migrationBuilder.InsertData(
                table: "ServiceTypes",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("0faf71ed-b44d-4d14-b760-8cfada91f980"), "HR" },
                    { new Guid("36072dc7-39e8-4e5b-b416-1dec468a1151"), "IT" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Image", "NameAr", "NameEn", "ParentId" },
                values: new object[] { new Guid("99be2f6f-8d08-491f-8dca-523db1e2df4f"), null, "الشهادات والخطابات", "Letters and Certificates", new Guid("2a5e474f-b319-4f00-8908-6ea092668778") });

            migrationBuilder.CreateIndex(
                name: "IX_Bookmarks_ItemId",
                table: "Bookmarks",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_ParentId",
                table: "Categories",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_MetaData_RequestId",
                table: "MetaData",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestActivities_RequestActivityTypeId",
                table: "RequestActivities",
                column: "RequestActivityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestActivities_RequestId",
                table: "RequestActivities",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestAttachments_RequestId",
                table: "RequestAttachments",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestCommentAttachments_RequestCommentId",
                table: "RequestCommentAttachments",
                column: "RequestCommentId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestComments_RequestId",
                table: "RequestComments",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Requests_RequestPendingOnId",
                table: "Requests",
                column: "RequestPendingOnId");

            migrationBuilder.CreateIndex(
                name: "IX_Requests_ServiceId",
                table: "Requests",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Requests_StatusId",
                table: "Requests",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Requests_UserId",
                table: "Requests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestStatuses_ParentId",
                table: "RequestStatuses",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceMetaDataKeys_Key",
                table: "ServiceMetaDataKeys",
                column: "Key",
                unique: true,
                filter: "[Key] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceMetaDataKeys_KeyCode",
                table: "ServiceMetaDataKeys",
                column: "KeyCode",
                unique: true,
                filter: "[KeyCode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceMetaDataKeys_ServiceId",
                table: "ServiceMetaDataKeys",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Services_CategoryId",
                table: "Services",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Services_FormCode",
                table: "Services",
                column: "FormCode");

            migrationBuilder.CreateIndex(
                name: "IX_Services_ServiceTypeId",
                table: "Services",
                column: "ServiceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceVisibilityManagement_VisibilityCode",
                table: "ServiceVisibilityManagement",
                column: "VisibilityCode");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceVisibilityManagement_ServiceId_VisibilityCode_VisibilityValue",
                table: "ServiceVisibilityManagement",
                columns: new[] { "ServiceId", "VisibilityCode", "VisibilityValue" },
                unique: true,
                filter: "[VisibilityCode] IS NOT NULL AND [VisibilityValue] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Surveys_RequestId",
                table: "Surveys",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Surveys_StatusId",
                table: "Surveys",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Surveys_SurveyFormId",
                table: "Surveys",
                column: "SurveyFormId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskActions_ActionId",
                table: "TaskActions",
                column: "ActionId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskActions_TaskId",
                table: "TaskActions",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskAttachments_TaskId",
                table: "TaskAttachments",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_BpmTaskId",
                table: "Tasks",
                column: "BpmTaskId",
                unique: true,
                filter: "[BpmTaskId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_RequestId",
                table: "Tasks",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_TakenActionId",
                table: "Tasks",
                column: "TakenActionId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_TaskFormId",
                table: "Tasks",
                column: "TaskFormId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApproverRequestAllowance");

            migrationBuilder.DropTable(
                name: "Bookmarks");

            migrationBuilder.DropTable(
                name: "MetaData");

            migrationBuilder.DropTable(
                name: "RequestActivities");

            migrationBuilder.DropTable(
                name: "RequestAttachments");

            migrationBuilder.DropTable(
                name: "RequestCommentAttachments");

            migrationBuilder.DropTable(
                name: "ServiceMetaDataKeys");

            migrationBuilder.DropTable(
                name: "ServiceVisibilityManagement");

            migrationBuilder.DropTable(
                name: "Surveys");

            migrationBuilder.DropTable(
                name: "TaskActions");

            migrationBuilder.DropTable(
                name: "TaskAttachments");

            migrationBuilder.DropTable(
                name: "RequestActivityTypes");

            migrationBuilder.DropTable(
                name: "RequestComments");

            migrationBuilder.DropTable(
                name: "VisibilityManagement");

            migrationBuilder.DropTable(
                name: "SurveysStatuses");

            migrationBuilder.DropTable(
                name: "SurveysForms");

            migrationBuilder.DropTable(
                name: "Tasks");

            migrationBuilder.DropTable(
                name: "Requests");

            migrationBuilder.DropTable(
                name: "Actions");

            migrationBuilder.DropTable(
                name: "RequestPendingOns");

            migrationBuilder.DropTable(
                name: "Services");

            migrationBuilder.DropTable(
                name: "RequestStatuses");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "ServiceTypes");

            migrationBuilder.DropSequence(
                name: "RequestSequence");

            migrationBuilder.DropSequence(
                name: "StatusId");

            migrationBuilder.DropSequence(
                name: "SurveyNumber");
        }
    }
}
