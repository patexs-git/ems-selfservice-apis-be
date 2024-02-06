using System.IO;
using System.Net.Http;
using System.Reflection;
using AutoMapper;
using Youxel.Helpers;
using Youxel.Helpers.HttpClientHelper.ExternalHelper;
using Youxel.Helpers.HttpClientHelper.InternalHelper;
using Youxel.Repositories;
using Youxel.ServiceCatalog;
using Youxel.EntityFramework;
using MediatR;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.FeatureManagement;
using Microsoft.Identity.Web;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using NetCore.AutoRegisterDi;
using Newtonsoft.Json.Converters;
using SelfService.Api.Authorization.Handlers;
using SelfService.Api.Authorization.Requirements;
using SelfService.Api.Helpers;
//using SelfService.CronJob.Jobs.EmployeeJobVacanciesMatching;
//using SelfService.CronJob.Jobs.EmployeeProfile;
using SelfService.CronJob.Jobs.JobVacancies;
using SelfService.DAL.DataContext;
using SelfService.DAL.DataInitializer;
using SelfService.DAL.Repository;
using SelfService.Domain.Abstraction;
using SelfService.Domain.DomainEvents;
using SelfService.Domain.DTO.Configuration;
using SelfService.Services.Profiler.MappingProfiles;
using SelfService.Services.Services.RequestServices;
using SelfService.Services.Services.SelfServicesService;
using SelfService.Services.Services.SurveysService;
using SelfService.Services.Services.TasksService;
using SelfService.Services.Services.UserServices;
using SelfService.Services.Services.VisibilityManagement;
using SelfService.Services.Validation.SelfService;
using SelfService.Domain.IntegrationUrls;
using SelfService.Integration.Helpers.RestSharp;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.EMSRepository;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Integration.Repositories.FormRepository;
using SelfService.Integration.Repositories.JobInternalRepository;
using SelfService.Integration.Repositories.LeaveRepository;
using SelfService.Integration.Repositories.OracleRepository;
using SelfService.Integration.Repositories.SurveyRepository;
using SelfService.Integration.Repositories.TemplateRepository;
using SelfService.Integration.Repositories.UserRepository;
using SelfService.Services.DomainEvents;
using SelfService.Services.Helpers;
using SelfService.Services.Helpers.JsonHelper;
using SelfService.Services.Helpers.Mq.Publishers;
using SelfService.Services.InternalServices.SpecialCircuTransferRequestInternalServices;
using SelfService.Services.InternalServices.TasksInternalService;
using SelfService.Services.Services.Base;
using SelfService.Services.Services.CategoryService;
using SelfService.Services.Services.EmployeeEvaluationService;
using SelfService.Services.Services.EmployeeProfileService;
using SelfService.Services.Services.EMS;
using SelfService.Services.Services.EntrancePermissionRequestCheckTimesService;
using SelfService.Services.Services.EntrancePermissionService;
using SelfService.Services.Services.JobApplication;
using SelfService.Services.Services.JobInternal;
using SelfService.Services.Services.LeaveRequestService;
using SelfService.Services.Services.PrintServicesService.ServiceFactory;
using SelfService.Services.Services.PrintServicesService.ServiceFactory.ServiceImplementation;
using SelfService.Services.Services.Report;
using Swashbuckle.AspNetCore.SwaggerGen;
using System;
using Youxel.BaseServices;
using Youxel.DependencyInjection;
using Youxel.Helpers.ClaimHelper;
using IPublisher = SelfService.Services.Helpers.Mq.Publishers.IPublisher;
using ServiceFactory = SelfService.Services.Services.PrintServicesService.ServiceFactory.ServiceFactory;
using SelfService.Services.Services.IRService;
using SelfService.Services.Services.SystemConfigurationsService;
using SelfService.Services.Services.TrainingBudgetService;
using SelfService.Services.Services.EducationExpectionService;
using SelfService.Integration.Repositories.BitrixIntegrationRepository;
using SelfService.Services.Services.BitrixIntegrationService;
using SelfService.Services.Services.EmployeesJobVacancies;
using SelfService.Services.Services.ConsultationService;
using SelfService.Services.Services.DependentService;
using SelfService.Services.InternalServices.TemporaryAssignmentService;
using SelfService.Services.Services.SavingDeductionService;
using SelfService.Services.Services.SavingDeductionActionsService;
using SelfService.Services.Services.ExternalDataSharingService;
using SelfService.Integration.Repositories.EDSRepository;
using SelfService.Integration.Repositories.DependentsIntegrationRepository;
using SelfService.Services.Services.EMSFillVacancyService;
using SelfService.Services.Services.EMSFillVacancy;
using SelfService.Services.Services.FireForgetRepositoryHandlerService;
using SelfService.Services.Services.EMSRotationPlanPreparation;
using SelfService.Services.Services.EMSRotationPlanPreparationService;
using SelfService.Services.Services.EmployeeExemptionService;
using SelfService.Services.Services.GSTCService;
using SelfService.Services.InternalServices.EMSRotationRequestInternalService;
using SelfService.Services.Services.EMSFlowsDashboardService;
using SelfService.Services.Services.EMSReport;
using SelfService.Services.Services.EMSRotationSpecialDashboard;
using SelfService.Services.Services.EMSRotationSpecialDashboardService;
using SelfService.Services.Services.EMSRotationRequestService;
using SelfService.Services.InternalServices.CompensationInternalService;
using SelfService.Services.Services.EMSExpireEmpWorkingPeriodService;
using SelfService.Integration.Repositories.ExchangeServerRepository;
using SelfService.Services.Services.AuditService;
using SelfService.Services.Services.SeizureService;
using SelfService.Services.Services.InquiryService;
using SelfService.Entities.Entities;

namespace SelfService.Api.Extensions
{
    /// <summary>
    /// Static Class To Register Dependencies
    /// </summary>
    public static class ConfigureServicesExtension
    {
        #region Fields

        static string XmlCommentsFileName { get { var fileName = typeof(Startup).GetTypeInfo().Assembly.GetName().Name + ".xml"; return fileName; } }


        #endregion Fields

        /// <summary>
        /// Register All Methods
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        /// <returns></returns>
        public static IServiceCollection RegisterServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.RegisterCommonServices();
            services.DatabaseConfig(configuration);
            services.AddAutoMapper(Assembly.GetAssembly(typeof(AutoMapperConfig)));
            services.AddAuthenticationConfig(configuration);
            services.AddAuthorizationConfig();
            services.AppMetricsConfig();
            services.AddHttpClientHelpers();
            services.RegisterRepositories();
            services.RegisterIntegrationRepositories();
            services.RegisterValidators();
            services.RegisterServices();
            services.RegisterInternalServices();
            services.RegisterDomainEventHandlers();
            services.ConsoleRepositories();
            services.AddSingleton<ExternalServicesUrls>();
            services.AddSingleton<MicroServicesUrls>();
            services.AddControllers().AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
                options.SerializerSettings.Converters.Add(new StringEnumConverter());
                options.SerializerSettings.Converters.Add(new TrimmingConverter());
            });
            services.AddApiDocumentationServices();
            services.AddExternalMiddleWaresConfig(configuration);


            return services;
        }

        private static void AddExternalMiddleWaresConfig(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddFeatureManagement(configuration.GetSection("FeatureFlags"));
        }


        /// <summary>
        /// Add Database Configuration
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        private static void DatabaseConfig(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddYouxelDbContext<SelfServiceDbContext>(opts =>
                opts.UseSqlServer(configuration["ConnectionStrings:SelfServiceDatabase"]));

            services.AddSingleton<IDataInitializer, DataInitializer>();

        }


        private static void AppMetricsConfig(this IServiceCollection services)
        {
            services.AddMetrics();//Add this -> to set default metrics data configuration
        }
        /// <summary>
        /// Add Authentication Configuration0
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        private static void AddAuthenticationConfig(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddProtectWebApiWithMicrosoftIdentityPlatformV2(configuration)
                .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("BasicAuthentication", null);

            byte[] key = WebEncoders.Base64UrlDecode(configuration["Jwt:SecretKey"]);
            services.AddAuthentication(option =>
            {
                option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateIssuerSigningKey = false,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                };
            });
        }

        private static void AddAuthorizationConfig(this IServiceCollection services)
        {
            services.AddAuthorization(options =>
            {
                options.AddPolicy("HasTask",
                    policy => policy.Requirements.Add(new TaskAccessRequirement()));

                options.AddPolicy("TookAction",
                    policy => policy.Requirements.Add(new RequestAccessRequirement()));

                options.AddPolicy("IsAdmin",
                    policy => policy.Requirements.Add(new AdminRequestAccessRequirement()));
            });
            services.AddScoped<IAuthorizationHandler, RequestAccessAuthorizationHandler>();
            services.AddScoped<IAuthorizationHandler, TaskAccessAuthorizationHandler>();
            services.AddScoped<IAuthorizationHandler, AdminAccessAuthorizationHandler>();
        }



        /// <summary>
        /// Add Http Client Helpers
        /// </summary>
        /// <param name="services"></param>
        private static void AddHttpClientHelpers(this IServiceCollection services)
        {
            services.AddTransient<IHttpContextAccessor, HttpContextAccessor>();
            services.AddTransient<HttpClient>();
            services.AddSingleton<IjusoorMiddlewareServiceUrls>();
            services.AddSingleton<IjusoorMicroservicesUrls>();
            services.AddTransient<IInternalHttpClient, InternalHttpClient>();
            services.AddTransient<IExternalHttpClient, ExternalHttpClient>();
            services.AddHttpClient();

            services.AddTransient<IRestSharpContainer, RestSharpContainer>();
        }

        /// <summary>
        /// Register Repositories
        /// </summary>
        /// <param name="services"></param>
        private static void RegisterRepositories(this IServiceCollection services)
        {
            services.AddScoped<IActionRepository, ActionRepository>();
            services.AddScoped<IIRequestRepository, RequestRepository>();
            services.AddScoped<IRequestStatusRepository, RequestStatusRepository>();
            services.AddScoped<ITaskRepository, TaskRepository>();
            services.AddScoped<IPendingOnRepository, PendingOnRepository>();
            services.AddScoped<IServiceRepository, ServiceRepository>();
            services.AddScoped<IStatusRepository, StatusRepository>();
            services.AddScoped<IJobVacancyRepository, JobVacancyRepository>();
            services.AddScoped<IPendingOnRepository, PendingOnRepository>();
            services.AddScoped<IRequestActivityRepository, RequestActivityRepository>();
            services.AddScoped<IRequestAttachmentRepository, RequestAttachmentRepository>();
            services.AddScoped<IEmployeeEvaluationService, EmployeeEvaluationService>();
            services.AddScoped<IServiceMetaDataRepository, ServiceMetaDataRepository>();
            services.AddScoped<IServiceVisibilityManagementRepository, ServiceVisibilityManagementRepository>();
            services.AddScoped<IVisibilityManagementRepository, VisibilityManagementRepository>();
            services.AddScoped<IVisibilityRepository, VisibilityRepository>();
            services.AddScoped<ISurveysRepository, SurveysRepository>();
            services.AddScoped<ISurveysFormRepo, SurveysRepoForm>();
            services.AddScoped<ISurveyStatusRepository, SurveyStatusRepository>();
            services.AddScoped<IReportRepository, ReportRepository>();
            services.AddScoped<ICommonServiceRepository, CommonServiceRepository>();
            services.AddScoped<ISystemConfigurationsRepository, SystemConfigurationsRepository>();
            services.AddScoped<ITrainingBudgetRepository, TrainingBudgetRepository>();
            services.AddScoped<ICourseRepository, CourseRepository>();
            services.AddScoped<ICourseTrainingBudgetRepository, CourseTrainingBudgetRepository>();
            services.AddScoped<IAdminDashboardRequestRepository, AdminDashboardRequestRepository>();
            services.AddScoped<ISpecialCircuTransferRequestRepository, SpecialCircuTransferRequestRepository>();
            services.AddScoped<IJobApplicationRepository, JobApplicationRepository>();
            services.AddScoped<IJobApplicationInterviewRepository, JobApplicationInterviewRepository>();
            services.AddScoped<IJobApplicationInterviewQuestionsResultRepository, JobApplicationInterviewQuestionsResultRepository>();
            services.AddScoped<IJobApplicationAssessmentResultRepository, JobApplicationAssessmentResultRepository>();
            services.AddScoped<IEmployeeProfileRepository, EmployeeProfileRepository>();
            services.AddScoped<IEmployeesJobVacanciesRepository, EmployeesJobVacanciesRepository>();
            services.AddScoped<IGeneralSettingsConfigRepository, GeneralSettingsConfigRepository>();
            services.AddScoped<IDelegationsRepository, DelegationsRepository>();
            services.AddScoped<IEducationExpectionsRepository, EducationExpectionsRepository>();
            services.AddScoped<IServiceFieldsVisibilityManagementRepo, ServiceFieldsVisibilityManagementRepo>();
            //services.AddScoped<IEmployeeJobVacanciesMatching, EmployeeJobVacanciesMatching>();
            services.AddScoped<IJobVacancies, JobVacancies>();
            //services.AddScoped<IEmployeeProfile, EmployeeProfile>();

            services.AddScoped<IParamAppliedDuringSmartMatchJobConfigRepository, ParamAppliedDuringSmartMatchJobConfigRepository>();
            // HangFireService
            services.AddScoped<IRequestMonitorRepository, RequestMonitorRepository>();
            services.AddScoped<ISmartMatchDailyNotificationRepository, SmartMatchDailyNotificationRepository>();
            services.AddScoped<ISmartMatchNotificationHistoryRepository, SmartMatchNotificationHistoryRepository>();
            services.AddScoped<IBitrixIntegrationRepository, BitrixIntegrationRepository>();
            services.AddScoped<IConsultationRepository, ConsultationRepository>();
            services.AddScoped<IDependentsIntegrationRepository, DependentsIntegrationRepository>();


            services.AddScoped<IK9ConfigurationsRepository, K9ConfigurationsRepository>();
            services.AddScoped<IRelocationConfigurationsRepository, RelocationConfigurationsRepository>();
            services.AddScoped<ITransportationConfigurationsRepository, TransportationConfigurationsRepository>();
            services.AddScoped<IHousingConfigurationsRepository, HousingConfigurationsRepository>();
            services.AddScoped<IFieldPortAllowanceConfigurationsRepository, FieldPortAllowanceConfigurationsRepository>();
            services.AddScoped<IDistantLocationConfigurationsRepository, DistantLocationConfigurationsRepository>();
            services.AddScoped<IJobApplicationCompensationDataRepository, JobApplicationCompensationDataRepository>();
            services.AddScoped<IDependentRepository, DependentRepository>();
            services.AddScoped<ISavingDeductionRepository, SavingDeductionRepository>();
            services.AddScoped<ISavingDeductionActionsRepository, SavingDeductionActionRepository>();
            services.AddScoped<IEmployeeEvaluationRepository, EmployeeEvaluationRepository>();
            services.AddScoped<IEDSRepository, EDSRepository>();
            services.AddScoped<ITemporaryAssignmentConfigurationRepository, TemporaryAssignmentConfigurationRepository>();

            
            //services.AddScoped<IGeneralConfigurationRepository, GeneralConfigurationRepository>();
            services.AddScoped<IEMSGeneralConfigurationRepository, EMSGeneralConfigurationRepository>();
            services.AddScoped<IMobilityEngineConfigurationRepository, MobilityEngineConfigurationRepository>();
            services.AddScoped<IEMSMobilityEngineViolationsRepository, EMSMobilityEngineViolationsRepository>();
            services.AddScoped<IEMSMobIndexConfigRepository, EMSMobIndexConfigRepository>();
            services.AddScoped<IEMSTransferProcessDashboardRepositoy, EMSTransferProcessDashboardRepositoy>();
          
            services.AddScoped<IEMSTempAssignmentRequestsDashboardsRepository, EMSTempAssignmentRequestsDashboardsRepository>();
            services.AddScoped<IEMSExceptionalTransferRequestsDashboardsRepository, EMSExceptionalTransferRequestsDashboardsRepository>();
            services.AddScoped<IEMSRotationExtensionRequestsDashboardRepository, EMSRotationExtensionRequestsDashboardRepository>();

            services.AddTransient<ICompensationConfigurationsRepository, CompensationConfigurationsRepository>();
            services.AddScoped<IEMSMobilityFillVacancyRepository, EMSMobilityFillVacancyRepository>();
            services.AddScoped<IEMSMobilityFillVacancyCandidateRepository, EMSMobilityFillVacancyCandidateRepository>();
            services.AddTransient<IEMSRotationPlanPreparationRepository, EMSRotationPlanPreparationRepository>();
            services.AddTransient<IEmployeeExemptionRepository, EmployeeExemptionRepository>();
            services.AddTransient<IEMSRotationRequestRepository, EMSRotationRequestRepository>();
            services.AddScoped<IEMSRotationCandidateRepository, EMSRotationCandidateRepository>();
            services.AddScoped<IEMSRotationCandidateDestinationRepository,EMSRotationCandidateDestinationRepository>();
            services.AddScoped<IEMSScoreCriteriaConfigurationRepository, EMSScoreCriteriaConfigurationRepository>();
            services.AddScoped<IEMSScoreCriteriaEmployeeConfigurationRepository, EMSScoreCriteriaEmployeeConfigurationRepository>();
            services.AddScoped<IEMSRotationProcessGridRepository, EMSRotationProcessGridRepository>(); 
            services.AddScoped<IAuditReportService, AuditReportService>();
            services.AddScoped<IRequestsValidationIntegRepository, RequestsValidationIntegRepository>();
            services.AddScoped<ISeizureRepository, SiezureRepository>();
            services.AddScoped<ISeizureRolesRepository, SeizureRolesRepository>();
        }

        /// <summary>
        /// Register Integration Layer Repositories
        /// </summary>
        public static void RegisterIntegrationRepositories(this IServiceCollection services)
        {
            services.AddScoped<IBpmRepository, BpmRepository>();
            services.AddScoped<IHttpClientRepository, HttpClientRepository>();
            services.AddScoped<IFileRepository, FileRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ISurveyRepository, SurveyRepository>();
            services.AddScoped<ILeaveIntegrationRepository, LeaveIntegrationRepository>();
            services.AddScoped<ITemplateRepository, TemplateRepository>();
            services.AddScoped<IIRRepository, IRRepository>();
            services.AddScoped<IEMSRepository, EMSRepository>();
            services.AddScoped<IOracleRepository, OracleRepository>();
            services.AddScoped<IJobInternalRepository, JobInternalRepository>();
            services.AddScoped<IBusinessOwnersBasedOnImpactedApps, BusinessOwnersBasedOnImpactedAppsRepository>();
        }
        /// <summary>
        /// Register Business Validators
        /// </summary>
        /// <param name="services"></param>
        public static void RegisterValidators(this IServiceCollection services)
        {
            services.AddTransient(typeof(IValidator<>), typeof(Validator<>));
        }

        /// <summary>
        /// Register Services
        /// </summary>
        /// <param name="services"></param>
        private static void RegisterServices(this IServiceCollection services)
        {
            services.AddSingleton<ITelemetryInitializer, RequestBodyInitializer>();
            services.AddTransient<ISelfServiceConfiguration, SelfServiceConfiguration>();
            services.AddTransient<ISelfServicesService, SelfServicesService>();
            services.AddTransient<ITasksService, TasksService>();
            services.AddTransient<IRequestService, RequestService>();
            services.AddTransient<IClaimHelper, ClaimHelper>();
            services.AddTransient<ICategoryService, CategoryService>();
            services.AddTransient<IUserManagementServiceBuilder, UserManagementServiceBuilder>();
            services.AddTransient<IUserCacheService, UserCacheService>();
            services.AddTransient<IVisibilityManagementService, VisibilityManagementService>();
            services.AddTransient<ISelfServiceValidation, SelfServiceValidation>();
            services.AddScoped<VisibilityStaticValues>();
            services.AddTransient<ISurveysService, SurveysService>();
            services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();
            services.AddTransient<ILeaveRequestService, LeaveRequestService>();
            services.AddTransient<IEntrancePermissionService, EntrancePermissionService>();
            services.AddTransient<IEntrancePermissionRequestCheckTimesService, EntrancePermissionRequestCheckTimesService>();
            services.AddTransient<IServiceFactory, ServiceFactory>();
            services.AddTransient<IReportService, ReportService>();
            services.AddTransient<IIRRequestService, IRRequestService>();
            services.AddTransient<ISystemConfigurationsService, SystemConfigurationsService>();
            services.AddTransient<ITrainingBudgetService, TrainingBudgetService>();
            services.AddTransient<IEMSService, Services.Services.EMS.EMSService>();
            services.AddTransient<IInternalJobService, InternalJobService>();
            services.AddTransient<IJobApplicationService, JobApplicationService>();
            services.AddTransient<IEmployeeProfileService, EmployeeProfileService>();
            services.AddTransient<IEducationExpectionService, EducationExpectionService>();
            services.AddTransient<IBitrixIntegrationService, BitrixIntegrationService>();
            services.AddTransient<IEmployeesJobVacanciesService, EmployeesJobVacanciesService>();
            services.AddTransient<IConsultationService, ConsultationService>();
            services.AddTransient<IDependentService, DependentService>();
            services.AddTransient<ISavingDeductionService, SavingDeductionService>();
            services.AddTransient<ISavingDeductionActionService, SavingDeductionActionService>();
            services.AddTransient<IExternalDataSharingService, ExternalDataSharingService>();
            services.AddTransient<ICompensationService, CompensationService>();
            services.AddTransient<IEMSFillVacancyService, EMSFillVacancyService>();
            services.AddTransient<IFireForgetRepositoryHandler, FireForgetRepositoryHandler>();
            services.AddTransient<IEMSRotationPlanPreparationService, EMSRotationPlanPreparationService>();
            services.AddTransient<IEmployeeExemptionService, EmployeeExemptionService>();
            services.AddTransient<IEMSReportService, EMSReportService>();
            services.AddTransient<IEMSFlowsDashboardService, EMSFlowsDashboardService>();
            services.AddTransient<IEMSRotationSpecialDashboardService, EMSRotationSpecialDashboardService>();
            services.AddTransient<IEMSRotationRequestService, EMSRotationRequestService>();
            services.AddTransient<ISeizureService, SeizureService>();
            services.AddTransient<IInquiryService, InquiryService>();


            services.AddTransient<IGSTCService, GSTCService>();
            // services.AddTransient<IHangFireService, HangFireService > ();

            services.AddScoped<NewEmployeeDirect>();

            services.AddScoped<Func<string, IService>>(serviceProvider => key =>
            {
                return key switch
                {
                    "NewEmployeeDirect" => serviceProvider.GetService<NewEmployeeDirect>(),
                    "NewAutomatingJobInterviewsForm" => serviceProvider.GetService<NewEmployeeDirect>(),
                    "CertificateOfEmployeeAsPdf" => serviceProvider.GetService<NewEmployeeDirect>(),
                    "CertificateOfKafaatTrianeeAsPdf" => serviceProvider.GetService<NewEmployeeDirect>(),
                    "CertificateFinalApprovalAsPdf" => serviceProvider.GetService<NewEmployeeDirect>(),
                    _ => throw new NotImplementedException()
                };
            });
            services.AddScoped<IEMSCandidateRotationDurationExtensionService, EMSCandidateRotationDurationExtensionService>();
        }

        /// <summary>
        /// Register Internal Services
        /// </summary>
        /// <param name="internalServices"></param>
        private static void RegisterInternalServices(this IServiceCollection internalServices)
        {
            internalServices.AddScoped<ISpecialCircuTransferRequestInternalServices, SpecialCircuTransferRequestInternalServices>();
            internalServices.AddScoped<ITasksInternalService, TasksInternalService>();
            internalServices.AddScoped<ITemporaryAssignmentInternalService, TemporaryAssignmentInternalService>();
            internalServices.AddScoped<IEMSRotationRequestInternalService, EMSRotationRequestInternalService>();
            internalServices.AddScoped<ICompensationInternalService, CompensationInternalService>();
        }

        /// <summary>
        /// Register Main Core Service
        /// </summary>
        /// <param name="services"></param>
        private static void RegisterCommonServices(this IServiceCollection services)
        {
            services.AddSingleton<IPublisher, Publisher>();
            services.AddTransient(typeof(IServiceBaseParameter<,>), typeof(ServiceBaseParameter<,>));
            var servicesToScan = Assembly.GetAssembly(typeof(CategoryService)); //..or whatever assembly you need
            services.RegisterAssemblyPublicNonGenericClasses(servicesToScan)
                .Where(c => c.Name.EndsWith("Service"))
                .AsPublicImplementedInterfaces();
            services.RegisterAssemblyPublicNonGenericClasses(servicesToScan)
                .Where(c => c.Name.EndsWith("Validator"))
                .AsPublicImplementedInterfaces();
            services.RegisterAssemblyPublicNonGenericClasses(Assembly.GetAssembly(typeof(IFormRepository)))
                .Where(c => c.Name.EndsWith("Repository"))
                .AsPublicImplementedInterfaces();
            services.RegisterGenericRepositories();
            services.AddScoped<IExchangeServerRepository, ExchangeServerRepository>();
        }


        private static void RegisterDomainEventHandlers(this IServiceCollection services)
        {
            services.AddScoped<IDomainEventManager, DomainEventManager>();
            services.AddMediatR(typeof(DomainEventManager).Assembly);
        }


        private static void AddApiDocumentationServices(this IServiceCollection services)
        {
            services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
            });
            services.AddVersionedApiExplorer(options =>
            {
                // add the versioned api explorer, which also adds IApiVersionDescriptionProvider service
                //  note: the specified format code will format the version as "'v'major[.minor][-status]"
                options.GroupNameFormat = "'v'VVV";

                // note: this option is only necessary when versioning by url segment. the SubstitutionFormat
                // can also be used to control the format of the API version in route templates

                options.SubstituteApiVersionInUrl = true;
            });

            services.AddSwaggerGen(options =>
            {
                options.IncludeXmlComments(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly()?.Location) ?? string.Empty,
                    XmlCommentsFileName));
                var security = new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] { }

                    }
                };
                options.OperationFilter<SwaggerRequiredHeaderParameter>();
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme."
                });
                options.AddSecurityRequirement(security);
                options.EnableAnnotations();
            });
            services.AddSwaggerGenNewtonsoftSupport();
        }

        private static void ConsoleRepositories(this IServiceCollection services)
        {

            services.AddScoped<IConsoleRepository, ConsoleRepository>();


        }
    }
}
