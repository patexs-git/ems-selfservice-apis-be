using Microsoft.EntityFrameworkCore;
using SelfService.DAL.Configurations;
using SelfService.DAL.DataInitializer;
using SelfService.Entities;
using SelfService.Entities.Consts;
using SelfService.Entities.Entities;
using SelfService.Entities.Enum;
using System;
using System.Xml.Linq;

namespace SelfService.DAL.DataContext
{
    public class SelfServiceDbContext : DbContext
    {
        private readonly IDataInitializer _dataInitializer;

        public SelfServiceDbContext()
        {

        }

        public SelfServiceDbContext(DbContextOptions<SelfServiceDbContext> options, IDataInitializer dataInitializer) : base(options)
        {
            _dataInitializer = dataInitializer;
        }

        public virtual DbSet<EducationExpection> EducationExpections { get; set; }
        public virtual DbSet<SelfService.Entities.Entities.Action> Actions { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Request> Requests { get; set; }
        public virtual DbSet<RequestActivity> RequestActivities { get; set; }
        public virtual DbSet<RequestActivityType> RequestActivityTypes { get; set; }
        public virtual DbSet<RequestAttachment> RequestAttachments { get; set; }
        public virtual DbSet<RequestSubmittedForms> RequestSubmittedForms { get; set; }
        public virtual DbSet<RequestComment> RequestComments { get; set; }
        public virtual DbSet<RequestCommentAttachment> RequestCommentAttachments { get; set; }
        public virtual DbSet<RequestPendingOn> RequestPendingOns { get; set; }
        public virtual DbSet<Service> Services { get; set; }
        public virtual DbSet<Entities.Entities.ServiceType> ServiceTypes { get; set; }
        public virtual DbSet<RequestStatus> RequestStatuses { get; set; }
        public virtual DbSet<Task> Tasks { get; set; }
        public virtual DbSet<TaskAction> TaskActions { get; set; }
        public virtual DbSet<RfpDetail> RfpDetails { get; set; }
        public virtual DbSet<PrDetail> PrDetails { get; set; }
        public virtual DbSet<PoDetail> PoDetail { get; set; }
        public virtual DbSet<TaskAttachment> TaskAttachments { get; set; }
        public virtual DbSet<ServiceMetaDataKeys> ServiceMetaDataKeys { get; set; }
        public virtual DbSet<ServiceVisibilityManagement> ServiceVisibilityManagement { get; set; }
        public virtual DbSet<VisibilityManagement> VisibilityManagement { get; set; }
        public virtual DbSet<Surveys> Surveys { get; set; }
        public virtual DbSet<SurveysStatus> SurveysStatuses { get; set; }
        public virtual DbSet<SurveysForms> SurveysForms { get; set; }
        public virtual DbSet<EntrancePermissionRequestStatus> EntrancePermissionsRequestStatus { get; set; }
        public virtual DbSet<EntrancePermissionRequestCheckTimes> EntrancePermissionsRequestCheckingTimes { get; set; }
        public virtual DbSet<EntrancePermissionRequests> EntrancePermissionsRequests { get; set; }
        public virtual DbSet<Delegations> Delegations { get; set; }
        public virtual DbSet<EmployeeEvaluation> EmployeeEvaluations { get; set; }
        public virtual DbSet<ServiceCategory> ServiceCategories { get; set; }
        public virtual DbSet<RequestsMonitor> RequestsMonitor { get; set; }

        public virtual DbSet<ConsoleService> ConsoleServices { get; set; }
        public virtual DbSet<ConsoleRequest> ConsoleRequests { get; set; }
        public virtual DbSet<ConsoleGroup> ConsoleGroups { get; set; }
        public virtual DbSet<ConsoleServiceGroup> ConsoleServiceGroup { get; set; }
        public virtual DbSet<ConsoleUserService> ConsoleUserServices { get; set; }
        public virtual DbSet<CommonService> CommonServices { get; set; }
        public virtual DbSet<IRRequest> IRRequests { get; set; }
        public virtual DbSet<SystemConfigurations> SystemConfigurations { get; set; }
        public virtual DbSet<TR_Budget> TR_Budgets { get; set; }
        public virtual DbSet<TR_Course> TR_Courses { get; set; }
        public virtual DbSet<TR_CourseTrainingBudget> TR_CourseTrainingBudgets { get; set; }
        public virtual DbSet<TR_Training_Budget_History> TR_Training_Budgets_History { get; set; }
        public virtual DbSet<TR_Courses_History> TR_Courses_History { get; set; }
        public virtual DbSet<SpecialCaseScoringConfiguration> SpecialCaseScoringConfigurations { get; set; }
        public virtual DbSet<ITReceiveRequestConfiguration> ITReceiveRequestConfigurations { get; set; }
        public virtual DbSet<OnboardingChecklistConfiguration> OnboardingChecklistConfigurations { get; set; }
        public virtual DbSet<HandoverChecklistConfiguration> HandoverChecklistConfigurations { get; set; }

        public virtual DbSet<SpecialCircuTransferRequest> SpecialCircuTransferRequest { get; set; }
        public virtual DbSet<AdminDashboardRequestList> AdminDashboardRequest { get; set; }
        public virtual DbSet<ScoringEngineConfigurations> ScoringEngineConfigurations { get; set; }
        public virtual DbSet<TieBreakCriteriaConfigurations> TieBreakCriteriaConfigurations { get; set; }
        //===================================Phaase2=====================================
        public virtual DbSet<JobApplication> JobApplication { get; set; }
        public virtual DbSet<JobApplicationCompensationData> JobApplicationCompensationData { get; set; }
        public virtual DbSet<JobApplicationInterview> JobApplicationInterview { get; set; }
        public virtual DbSet<JobStatus> JobStatus { get; set; }
        public virtual DbSet<JobVacancy> JobVacancy { get; set; }
        public virtual DbSet<RelativesDeclaration> RelativesDeclaration { get; set; }
        public virtual DbSet<InterviewAssessmentWeightageConfigurations> InterviewAssessmentWeightageConfigurations { get; set; }
        public virtual DbSet<GeneralSettingsConfigurations> GeneralSettingsConfigurations { get; set; }
        public virtual DbSet<ParamAppliedDuringSmartMatchJobConfigurations> ParamAppliedDuringSmartMatchJobConfigurations { get; set; }
        public virtual DbSet<InterviewEvaluationTemplateConfigurations> InterviewEvaluationTemplateConfigurations { get; set; }
        public virtual DbSet<SLARequirementsConfigurations> SLARequirementsConfigurations { get; set; }
        public virtual DbSet<SmartJobMatchingNotificationsConfigurations> SmartJobMatchingNotificationsConfigurations { get; set; }
        public virtual DbSet<EmployeeProfile> EmployeeProfile { get; set; }
        public virtual DbSet<EmployeesJobVacancies> EmployeesJobVacancies { get; set; }
        public virtual DbSet<SmartMatchDailyNotification> SmartMatchDailyNotification { get; set; }
        public virtual DbSet<SmartMatchNotificationHistory> SmartMatchNotificationHistory { get; set; }
        public virtual DbSet<K9Configurations> K9Configurations { get; set; }
        public virtual DbSet<RelocationConfigurations> RelocationConfigurations { get; set; }
        public virtual DbSet<DistantLocationConfigurations> DistantLocationConfigurations { get; set; }
        public virtual DbSet<TransportationConfigurations> TransportationConfigurations { get; set; }
        public virtual DbSet<HousingConfigurations> HousingConfigurations { get; set; }
        public virtual DbSet<FieldPortAllowanceConfigurations> FieldPortAllowanceConfigurations { get; set; }
        public virtual DbSet<Consultation> Consultations { get; set; }
        public virtual DbSet<Dependent> Dependent { get; set; }
        public virtual DbSet<SavingDeduction> SavingDeductions { get; set; }
        public virtual DbSet<SavingDeductionAction> SavingDeductionActions { get; set; }
        public virtual DbSet<TemporaryAssignmentConfiguration> TemporaryAssignmentConfigurations { get; set; }
        //public virtual DbSet<GeneralConfiguration> GeneralConfiguration { get; set; }
        public virtual DbSet<EMSGeneralConfiguration> EMSGeneralConfigurations { get; set; }
        public virtual DbSet<EMSMobilityEngineConfiguration> EMSMobilityEngineConfigurations { get; set; }
        public virtual DbSet<EMSMobilityEngineViolations> EMSMobilityEngineViolations { get; set; }
        public virtual DbSet<EMSMobilityIndexConfiguration> EMSMobilityIndexConfigurations { get; set; }
        public virtual DbSet<EMSTransferProcesRequestsDashboard> EMSTransferProcesRequestsDashboards { get; set; }
        public virtual DbSet<EMSTempAssignmentRequestsDashboard> EMSTempAssignmentRequestsDashboards { get; set; }
        public virtual DbSet<EMSExceptionTransferRequestsDashboard> EMSExceptionTransferRequestsDashboards { get; set; }
        public virtual DbSet<EMSRotationExtensionRequestsDashboard> EMSRotationExtensionRequestsDashboards { get; set; }
        public virtual DbSet<EMSMobilityFillVacancy> EMSMobilityFillVacancies { get; set; }
        public virtual DbSet<EMSMobilityFillVacancyCandidate> EMSMobilityFillVacancyCandidates { get; set; }


        public virtual DbSet<CompensationConfigurations> CompensationConfigurations { get; set; }
        public virtual DbSet<EMSService> EMSServices { get; set; }
        public virtual DbSet<EMSGroup> EMSGroups { get; set; }
        public virtual DbSet<EMSServiceGroup> EMSServiceGroups { get; set; }
        public virtual DbSet<EMSRotationRequest> EMSRotationRequests { get; set; }
        public virtual DbSet<EMSRotationCandidate> EMSRotationCandidates { get; set; }
        public virtual DbSet<EMSRotationCandidateDestination> EMSRotationCandidateDestinations { get; set; }
        public virtual DbSet<EMSRotationPlanPreparation> EMSRotationPlanPreparations { get; set; }
        public virtual DbSet<EmployeeExemption> EmployeeExemptions { get; set; }


        public virtual DbSet<BusinessOwnersBasedOnImpactedApps> BusinessOwnersBasedOnImpactedApps { get; set; }
        public virtual DbSet<EMSScoreCriteriaConfiguration> EMSScoreCriteriaConfigurations { get; set; }
        public virtual DbSet<EMSScoreCriteriaEmployeeConfiguration> EMSScoreCriteriaEmployeeConfigurations { get; set; }

        public virtual DbSet<SeizureCategory> SeizureCategory { get; set; }
        public virtual DbSet<OutsideOfficer> OutsideOfficer { get; set; }
        public virtual DbSet<InsideOfficer> InsideOfficer { get; set; }
        public virtual DbSet<SeizureRequest> SeizureRequest { get; set; }
        public virtual DbSet<SeizureRequestHistory> SeizureRequestHistory { get; set; }
        public virtual DbSet<SeizureUsersRoles> SeizureUsersRole { get; set; }
        public virtual DbSet<ServiceFieldsVisibilityManagement> ServiceFieldsVisibilityManagements { get; set; }
        public virtual DbSet<ServiceAvailability> ServiceAvailability { get; set; }

        //#region Internal Job live dashboard
        //public virtual DbSet<OpenedVacanciesList> OpenedVacancies { get; set; }
        //public virtual DbSet<VacanciesRequestedForHiringList> VacanciesRequestedForHiring { get; set; }
        //public virtual DbSet<VacanciesPostedList> VacanciesPosted { get; set; }
        //public virtual DbSet<JobApplicationsList> JobApplications { get; set; }
        //public virtual DbSet<AppsInCurrentManagerApprovalStageList> AppsInCurrentManagerApprovalStage { get; set; }
        //public virtual DbSet<AppsInRecruiterScreeningStageList> AppsInRecruiterScreeningStage { get; set; }
        //public virtual DbSet<AppsInInterviewStageList> AppsInInterviewStageService { get; set; }
        //public virtual DbSet<AppsInAssesmentStageList> AppsInAssesmentStage { get; set; }
        //public virtual DbSet<AppsInBusinessLineApprovalStageList> AppsInBusinessLineApprovalStage { get; set; }
        //public virtual DbSet<AppsInSecurityClearanceStageList> AppsInSecurityClearanceStage { get; set; }
        //public virtual DbSet<AppsInCompensationStageList> AppsInCompensationStage { get; set; }
        //public virtual DbSet<AppsInFinalApprovalStageList> AppsInFinalApprovalStage { get; set; }
        //public virtual DbSet<HandoverRequestList> HandoverRequest { get; set; }
        //#endregion

        #region Internal Job overview dashboard
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasSequence<long>("RequestSequence").StartsAt(1000).IncrementsBy(1);
            modelBuilder.HasSequence<int>("StatusId").StartsAt(0).IncrementsBy(1);
            modelBuilder.HasSequence<int>("SurveyNumber").StartsAt(0).IncrementsBy(1);
            modelBuilder.HasAnnotation("ProductVersion", "2.2.6-servicing-10079");
            modelBuilder.ApplyConfiguration(new ActionConfig());
            modelBuilder.ApplyConfiguration(new CategoriesConfig());
            modelBuilder.ApplyConfiguration(new RequestActivityConfig());
            modelBuilder.ApplyConfiguration(new RequestActivityTypeConfig());
            modelBuilder.ApplyConfiguration(new RequestConfig());
            modelBuilder.ApplyConfiguration(new RequestPendingOnConfig());
            modelBuilder.ApplyConfiguration(new RequestCommentsConfig());
            modelBuilder.ApplyConfiguration(new ServicesConfig());
            modelBuilder.ApplyConfiguration(new StatusConfig());
            modelBuilder.ApplyConfiguration(new TaskActionConfig());
            modelBuilder.ApplyConfiguration(new TaskConfig());
            modelBuilder.ApplyConfiguration(new ServiceMetaDataKeyConfig());
            modelBuilder.ApplyConfiguration(new ServiceVisibilityConfig());
            modelBuilder.ApplyConfiguration(new SurveysConfig());
            modelBuilder.ApplyConfiguration(new SurveryStatusConfig());
            modelBuilder.ApplyConfiguration(new EntrancePermissionsRequestsConfig());
            modelBuilder.ApplyConfiguration(new EntrancePermissionsRequestCheckingTimesConfig());
            modelBuilder.ApplyConfiguration(new DelegationsConfig());
            modelBuilder.ApplyConfiguration(new EmployeeEvaluationConfig());
            modelBuilder.ApplyConfiguration(new SavingDeductionConfig());
            modelBuilder.ApplyConfiguration(new SavingDeductionActionConfig());

            modelBuilder.Entity<TR_Course>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<TR_Budget>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<TR_Courses_History>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<TR_Training_Budget_History>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.ApplyConfiguration(new SpecialCircuTransferRequestConfig());
            modelBuilder.ApplyConfiguration(new SpecialCaseScoringConfig());
            modelBuilder.ApplyConfiguration(new ITReceiveRequestConfig());
            modelBuilder.ApplyConfiguration(new OnboardingChecklistConfig());
            modelBuilder.ApplyConfiguration(new HandoverChecklistConfig());
            modelBuilder.ApplyConfiguration(new AdminDashboardConfig());
            modelBuilder.ApplyConfiguration(new ConsultationConfig());
            //#region //live dashboard
            //modelBuilder.ApplyConfiguration(new OpenedVacanciesConfig());
            //modelBuilder.ApplyConfiguration(new VacanciesRequestedForHiringConfig());
            //modelBuilder.ApplyConfiguration(new VacanciesPostedConfig());
            //modelBuilder.ApplyConfiguration(new JobApplicationsConfig());
            //modelBuilder.ApplyConfiguration(new AppsInCurrentManagerApprovalStageConfig());
            //modelBuilder.ApplyConfiguration(new AppsInRecruiterScreeningStageConfig());
            //modelBuilder.ApplyConfiguration(new AppsInInterviewStageConfig());
            //modelBuilder.ApplyConfiguration(new AppsInAssesmentStageConfig());
            //modelBuilder.ApplyConfiguration(new AppsInBusinessLineApprovalStageConfig());
            //modelBuilder.ApplyConfiguration(new AppsInSecurityClearanceStageConfig());
            //modelBuilder.ApplyConfiguration(new AppsInCompensationStageConfig());
            //modelBuilder.ApplyConfiguration(new AppsInFinalApprovalStageConfig());
            //modelBuilder.ApplyConfiguration(new HandoverRequestConfig());
            //#endregion

            modelBuilder.ApplyConfiguration(new JobApplicationCompensationDataConfig());
            modelBuilder.ApplyConfiguration(new JobApplicationConfig());
            modelBuilder.ApplyConfiguration(new JobApplicationInterviewConfig());
            modelBuilder.ApplyConfiguration(new JobVaccancyConfig());
            modelBuilder.ApplyConfiguration(new RelativesDeclarationConfig());
            modelBuilder.ApplyConfiguration(new JobApplicationInterviewQuestionsResultConfig());
            modelBuilder.ApplyConfiguration(new JobApplicationAssessmentResultConfig());
            modelBuilder.ApplyConfiguration(new EMSServiceConfig());
            modelBuilder.ApplyConfiguration(new EMSGroupConfig());
            modelBuilder.ApplyConfiguration(new EMSServiceGroupConfig());
            modelBuilder.ApplyConfiguration(new EMSRotationPlanPreparationConfig());
            modelBuilder.ApplyConfiguration(new EmployeeExemptionConfig());

            modelBuilder.ApplyConfiguration(new EMSRotationRequestConfig());
            modelBuilder.ApplyConfiguration(new EMSRotationCandidateConfig());
            modelBuilder.ApplyConfiguration(new EMSRotationCandidateDestinationConfig());


            modelBuilder.Entity<Request>()
                    .HasOne(r => r.SavingDeduction)
                    .WithOne(s => s.Request)
                    .HasForeignKey<SavingDeduction>(s => s.RequestId);

            modelBuilder.Entity<Request>()
                    .HasOne(r => r.SavingDeductionAction)
                    .WithOne(s => s.Request)
                    .HasForeignKey<SavingDeductionAction>(s => s.RequestId);
            #region SeedData

            modelBuilder.Entity<SelfService.Entities.Entities.Action>().HasData(_dataInitializer.SeedActions());
            modelBuilder.Entity<RequestStatus>().HasData(_dataInitializer.SeedStatuses());
            modelBuilder.Entity<RequestPendingOn>().HasData(_dataInitializer.SeedRequestPendingOns());
            modelBuilder.Entity<RequestActivityType>().HasData(_dataInitializer.SeedRequestActivityTypes());
            modelBuilder.Entity<Category>().HasData(_dataInitializer.SeedCategories());
            modelBuilder.Entity<Entities.Entities.ServiceType>().HasData(_dataInitializer.SeedServiceTypes());
            modelBuilder.Entity<VisibilityManagement>().HasData(_dataInitializer.SeedVisibilityManagements());
            modelBuilder.Entity<ServiceCategory>().HasData(_dataInitializer.SeedServiceCategories());
            modelBuilder.Entity<ConsoleService>().HasData(_dataInitializer.SeedConsoleServices());
            modelBuilder.Entity<ConsoleGroup>().HasData(_dataInitializer.SeedConsoleGroup());
            modelBuilder.Entity<ConsoleRequest>().HasData(_dataInitializer.SeedConsoleRequest());
            modelBuilder.Entity<ConsoleServiceGroup>().HasData(_dataInitializer.SeedConsoleServiceGroup());
            modelBuilder.Entity<ScoringEngineConfigurations>().HasData(_dataInitializer.SeedScoreEngineConfig());
            modelBuilder.Entity<TieBreakCriteriaConfigurations>().HasData(_dataInitializer.SeedTieBreakConfig());
            modelBuilder.Entity<InterviewAssessmentWeightageConfigurations>().HasData(_dataInitializer.SeedInterviewAssessmentWeightageConfig());
            modelBuilder.Entity<GeneralSettingsConfigurations>().HasData(_dataInitializer.SeedGeneralSettingsConfig());
            modelBuilder.Entity<InterviewEvaluationTemplateConfigurations>().HasData(_dataInitializer.SeedInterviewTempConfig());
            modelBuilder.Entity<ParamAppliedDuringSmartMatchJobConfigurations>().HasData(_dataInitializer.SeedParamAppliedDuringSmartMatchJobConfig());
            modelBuilder.Entity<SmartJobMatchingNotificationsConfigurations>().HasData(_dataInitializer.SeedSmartJobMatchingNotificationsConfig());
            modelBuilder.Entity<SLARequirementsConfigurations>().HasData(_dataInitializer.SeedSLARequirementsConfig());

            //===================================Phaase2=====================================
            modelBuilder.Entity<JobStatus>().HasData(_dataInitializer.SeedJobStatuses());
            modelBuilder.Entity<EMSService>().HasData(_dataInitializer.SeedEMSServices());
            modelBuilder.Entity<EMSGroup>().HasData(_dataInitializer.SeedEMSGroups());
            modelBuilder.Entity<EMSServiceGroup>().HasData(_dataInitializer.SeedEMSServiceGroups());

            //===================================Phaase3=====================================
            modelBuilder.Entity<TemporaryAssignmentConfiguration>().HasData(_dataInitializer.SeedTemporaryAssignmentConfiguration());
            //modelBuilder.Entity<GeneralConfiguration>().HasData(_dataInitializer.SeedGeneralConfiguration());
            modelBuilder.Entity<EMSGeneralConfiguration>().HasData(_dataInitializer.SeedEMSGeneralConfiguration());
            modelBuilder.Entity<EMSMobilityEngineConfiguration>().HasData(_dataInitializer.SeedMobilityEngineConfiguration());
            modelBuilder.Entity<EMSMobilityIndexConfiguration>().HasData(_dataInitializer.SeedEMSMobilityIndexConfiguration());


            #endregion SeedData
            base.OnModelCreating(modelBuilder);
        }

    }
}





