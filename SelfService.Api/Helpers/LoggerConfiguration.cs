using System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Serilog;

namespace SelfService.Api.Helpers
{
    /// <summary>
    /// Logger Configuration
    /// </summary>
    public static class LoggerConfigurations
    {
        //Method that will configure logger using appsettings.json file and combination of Code
        //This is an example that shows mix and match of both configuration approaches.
        /// <summary>
        /// 
        /// </summary>
        /// <param name="configuration"></param>
        /// <returns></returns>
        public static ILogger ConfigureLoggerForApplicationInsights(IConfiguration configuration)
        {
            var loggerConfiguration = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .Enrich.FromLogContext()//More on LogContext later
                .WriteTo.Console();//Write log data to console sink

            //Get the application insights key from the configuration
            var aiKey = configuration["ApplicationInsights:SelServiceInstrumentationKey"];

            //If we have ai key and it is not staging in Ideal scenario it can be Development
            if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") != EnvironmentName.Staging &&
                !string.IsNullOrEmpty(aiKey)) //If it is not Development environment 
            {
                //change the configuration to log info to the application insights user custom converter
                //Just an example to demonstrate how you can build logger configuration conditionally
                //This is just on of many ways not the only way 
                //Ignore the second parameter for now that is a custom converter
                // we will discuss in post about application insights
                //In short we can use it to edit logging before it get sent to Application insights for saving
                loggerConfiguration.WriteTo.ApplicationInsights(aiKey, new ConvertLogEventsToCustomTraceTelemetry());
            }
            //finally build the logger from the configuration
            //Assign the created logger to the Log Factory Logger instance
            //This will allows us to inject Serilog Logger into our code anywhere using Dependency injection 
            return loggerConfiguration.CreateLogger();
        }

    }
}
