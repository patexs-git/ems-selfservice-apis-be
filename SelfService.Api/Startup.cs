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
            new HangFireService(Configuration).JobStart();
            new HangFireService(Configuration).ExecuteActionJobVacancies();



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
    }
}