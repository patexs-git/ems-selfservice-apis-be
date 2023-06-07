using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Prometheus;
using SelfService.Api.Helpers;
using SelfService.Api.MiddleWare;
using SelfService.DAL.DataContext;
using SelfService.Integration.Repositories.BpmRepository;
using SelfService.Integration.Repositories.FileRepository;
using SelfService.Services.Helpers.Mq.Subscribers;
using Youxel.Middlewares;

namespace SelfService.Api.Extensions
{
    /// <summary>
    /// 
    /// </summary>
    public static  class AppConfigureExtension
    {
        /// <summary>
        /// General Configuration Method
        /// </summary>
        /// <param name="app"></param>
        /// <param name="env"></param>
        /// <param name="configuration"></param>
        /// <param name="fileRepository"></param>
        /// <param name="bpmRepository"></param>
        /// <param name="logger"></param>
        /// <param name="provider"></param>
        /// <returns></returns>
        public static IApplicationBuilder Configure(this IApplicationBuilder app, IWebHostEnvironment env,
            IConfiguration configuration, IFileRepository fileRepository, IBpmRepository bpmRepository,
            ILogger<RequestCommentSubscriber> logger,
            IApiVersionDescriptionProvider provider)
        {
            app.ConfigureCors();
            app.UseRouting();
            //app.UseMiddleware<HttpLoggingMiddleware>();

            app.UseHttpMetrics();//Add this line -> this is metric middleware which contains process of gathering metrics
            app.UseMetricServer();//Add this line -> I dont know why its needed but I believe there is good reason :)
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseHttpsRedirection();
            app.CreateDatabase();
            app.UseSwaggerAuthorized();

            app.SwaggerConfig(configuration,provider);
            StartRequestCommentConsumer(configuration, fileRepository, bpmRepository, logger);
            return app;
        }

        /// <summary>
        /// Configure Cors
        /// </summary>
        /// <param name="app"></param>
        public static void ConfigureCors(this IApplicationBuilder app)
        {
            app.UseCors(builder => builder
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader());
        }

        /// <summary>
        /// Create Database From Migration
        /// </summary>
        /// <param name="app"></param>
        public static void CreateDatabase(this IApplicationBuilder app)
        {
            try
            {
                using var scope =
                    app.ApplicationServices.CreateScope();
                using var context = scope.ServiceProvider.GetService<SelfServiceDbContext>();
                context.Database.Migrate();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                
                throw;
            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="app"></param>
        public static void UseCurrentCulture(this IApplicationBuilder app)
        {
            app.UseMiddleware<CurrentCultureMiddleware>();
        }

        /// <summary>
        /// User Swagger
        /// </summary>
        /// <param name="app"></param>
        /// <param name="configuration"></param>
        /// <param name="provider"></param>
        private static void SwaggerConfig(this IApplicationBuilder app, IConfiguration configuration, IApiVersionDescriptionProvider provider)
        {

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                string endPoint = configuration["SwaggerConfig:EndPoint"];
                string title = configuration["SwaggerConfig:Title"];
                // build a swagger endpoint for each discovered API version
                foreach (var description in provider.ApiVersionDescriptions)
                {
                    c.SwaggerEndpoint(string.Format(endPoint, description.GroupName),
                        string.Format(title,description.GroupName.ToUpperInvariant()) );
                }
            });
        }
        /// <summary>
        /// Swagger Locker Middleware
        /// </summary>
        /// <param name="builder"></param>
        /// <returns></returns>
        public static IApplicationBuilder UseSwaggerAuthorized(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SwaggerBasicAuthMiddleware>();
        }

        /// <summary>
        /// Run Request Comment Consumer
        /// </summary>
        private static void StartRequestCommentConsumer(IConfiguration configurations, IFileRepository fileRepository ,IBpmRepository bpmRepository , ILogger<RequestCommentSubscriber> logger)
        {
            // backgroundJobs.Schedule(() => escalationService.Escalate(), TimeSpan.FromMinutes(3));
            new RequestCommentSubscriber(configurations, fileRepository , bpmRepository , logger);
        }

    }
}
