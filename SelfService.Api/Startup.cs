using Youxel.Extensions.Exceptions;
using Youxel.Middlewares;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SelfService.Api.Extensions;
using SelfService.Api.MiddleWare;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Services.Helpers.Mq.Subscribers;
using Hangfire;
using SelfService.CronJob.HangFireService;
using Hangfire.SqlServer;
using SelfService.CronJob.Jobs.EmployeeJobVacanciesMatching;
using Hangfire.Dashboard;
using System.Collections.Generic;
using System;
using System.Data.SqlClient;
using Audit.SqlServer.Providers;
using Audit.SqlServer;
using Audit.WebApi;
using System.Linq;

namespace SelfService.Api
{
    /// <summary>
    /// StartUp Class
    /// </summary>
    public class Startup
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="configuration"></param>
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        /// <summary>
        /// Property
        /// </summary>
        public IConfiguration Configuration { get; }

        /// <summary>
        /// Dependencies Container
        /// </summary>
        /// <param name="services"></param>
        public void ConfigureServices(IServiceCollection services)
        {
            services.RegisterServices(Configuration);
            //HangFire Job
            services.AddHangfireServer();
            services.AddHangfire(configuration => configuration.UseSqlServerStorage(Configuration.GetConnectionString("SelfServiceDatabase")));
            JobStorage.Current = new SqlServerStorage(Configuration.GetConnectionString("SelfServiceDatabase"));
            //  Hangfire.GlobalConfiguration.Configuration.UseSqlServerStorage("appsettings");
            //new HangFireService(Configuration).AddOrUpdateJobVacancies();
            //new HangFireService(Configuration).JobStart();
            new HangFireService(Configuration).ExecuteActionJobVacancies();

            if (TestProvider(Configuration["LoggingDbConnectionString"], Configuration["AuditTabelName"]) || CreateProvider(Configuration["LoggingDbConnectionString"], Configuration["AuditTabelName"]))
            {
                services.AddMvc(mvc =>
                {
                    mvc.AddAuditFilter(config => config
                        .LogActionIf(d => d.ControllerName != "Audit" && d.ControllerName != "Lookups" && d.ControllerName != "Categories" && (d.ControllerName != "SelfServices" || !d.ActionName.ToLower().Contains("get")))
                        .IncludeHeaders(true)
                        .IncludeRequestBody(true)
                        .IncludeResponseBody(true));
                });

                Audit.Core.Configuration.Setup()
                    .UseCustomProvider(
                     new SqlDataProvider()
                     {
                         ConnectionString = Configuration["LoggingDbConnectionString"],
                         Schema = "dbo",
                         TableName = Configuration["AuditTabelName"],
                         IdColumnName = "EventId",
                         JsonColumnName = "JsonData",
                         LastUpdatedDateColumnName = "LastUpdatedDate",
                         CustomColumns = new List<CustomColumn>()
                        {
                        new CustomColumn("EventType", ev => ev.EventType),
                        new CustomColumn("ResponseStatusCode", ev => !ev.CustomFields.Keys.Contains("ResponseStatusCode") ? ev.GetWebApiAuditAction().ResponseStatusCode : ev.CustomFields["ResponseStatusCode"]),
                        new CustomColumn("ActionName", ev => !ev.CustomFields.Keys.Contains("ActionName") ? ev.GetWebApiAuditAction().ActionName : ev.CustomFields["ActionName"]),
                        new CustomColumn("ControllerName", ev => !ev.CustomFields.Keys.Contains("ControllerName") ? ev.GetWebApiAuditAction().ControllerName : ev.CustomFields["ControllerName"]),
                        new CustomColumn("Duration", ev => !ev.CustomFields.Keys.Contains("Duration") ? ev.Duration: ev.CustomFields["Duration"])
                     }
                     });
            }
            else
            {
                Audit.Core.Configuration.AuditDisabled = true;
            }

            //RecurringJob.AddOrUpdate<IEmployeeJobVacanciesMatching>(x => x.MatchEmployeeForJobVacanct(), "0 * * * *");
            // RecurringJob.AddOrUpdate<IEmployeeJobVacanciesMatching>(x => x.MatchEmployeeForJobVacanct(), Cron.Never());
            //IHangFireService.AddOrUpdateMatchEmployeeForJobVacanct();


        }

        /// <summary>
        /// Configure Http Pipeline
        /// </summary>
        /// <param name="app"></param>
        /// <param name="env"></param>
        /// <param name="fileRepository"></param>
        /// <param name="bpmRepository"></param>
        /// <param name="logger"></param>
        /// <param name="provider"></param>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IFileRepository fileRepository,
            IBpmRepository bpmRepository, ILogger<RequestCommentSubscriber> logger, IApiVersionDescriptionProvider provider)
        {
            app.UseCurrentCulture();
            app.ConfigureCustomExceptionMiddleware();
            app.UseMiddleware<SerilogRequestLogger>();
            //Add Encryption to specific apis
           // app.UseMiddleware<EncryptionMiddleware>();
            app.Configure(env, Configuration, fileRepository, bpmRepository, logger, provider);



            // Change `Back to site` link URL
            var DashBoardUrl = Configuration.GetSection("HangFire:DashBoardUrl").Value;
            var options = new DashboardOptions { AppPath = DashBoardUrl };
            // var options = new DashboardOptions { AppPath = "https://localhost:5001" };
            // var options2 = new DashboardOptions { AppPath = "http://20.216.10.20:1020" };
            // Map Dashboard to the `http://<your-app>/hangfire` URL.
            // app.UseHangfireDashboard("/hangfire", options);
            // app.UseHangfireDashboard("/hangfire", options2);

            app.UseHangfireDashboard(options: new DashboardOptions
            {
                Authorization = new[] { new HangfireDashboardAuthorizationFilter() }
            });
            app.UseEndpoints(endpoints => {
                endpoints.MapControllers();
                endpoints.MapHangfireDashboard();
            });

        }

        public class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
        {
            public bool Authorize(DashboardContext context)
            {
                var httpContext = context.GetHttpContext();

                // Allow all authenticated users to see the Dashboard (potentially dangerous).
                return true;
            }
        }
        private bool TestProvider(string connectionString, string tabel)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (var command = new SqlCommand($" IF OBJECT_ID (N'{tabel}', N'U') IS NOT NULL    SELECT 1 AS result ELSE SELECT 0 AS result;", connection))
                    {
                        var result = command.ExecuteScalar();

                        // Check if the query executed successfully
                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch
            {
                // Handle any exceptions that occur during the test
                return false;
            }
        }
        private bool CreateProvider(string connectionString, string tabel)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var command1Query = @$"
                                    CREATE TABLE [dbo].[{tabel}](
	                                    [EventId] [bigint] IDENTITY(1,1) NOT NULL,
	                                    [InsertedDate] [datetime] NOT NULL,
	                                    [LastUpdatedDate] [datetime] NULL,
	                                    [JsonData] [nvarchar](max) NOT NULL,
	                                    [EventType] [nvarchar](1000) NULL,
	                                    [ActionName] [nvarchar](1000) NULL,
	                                    [ControllerName] [nvarchar](1000) NULL,
	                                    [ResponseStatusCode] [nvarchar](1000) NULL,
	                                    [Duration] [nvarchar](1000) NULL,
                                     CONSTRAINT [PK_{tabel}] PRIMARY KEY CLUSTERED 
                                    (
	                                    [EventId] ASC
                                    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                                    ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
                                    ";

                    var command2Query = $"ALTER TABLE [dbo].[{tabel}] ADD  CONSTRAINT [DF__Event_{tabel}__Inser__5629CD9C]  DEFAULT (getutcdate()) FOR [InsertedDate]";

                    var checkCommandQuery = $" IF OBJECT_ID (N'{tabel}', N'U') IS NOT NULL    SELECT 1 AS result ELSE SELECT 0 AS result;";

                    var command = new SqlCommand(command1Query, connection);
                    command.ExecuteScalar();

                    var checkCommand = new SqlCommand(checkCommandQuery, connection);
                    var result = checkCommand.ExecuteScalar();
                    if (result == null || Convert.ToInt32(result) == 0)
                        return false;

                    var command_2 = new SqlCommand(command2Query, connection);
                    command_2.ExecuteScalar();

                    return true;
                }
            }
            catch
            {
                // Handle any exceptions that occur during the test
                return false;
            }
        }

    }
}