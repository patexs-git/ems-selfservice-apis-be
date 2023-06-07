using System;
using System.Linq;
using System.Net;
using Youxel.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Serilog;
using Task = System.Threading.Tasks.Task;
using Youxel.Exceptions;

namespace Youxel.Extensions.Exceptions
{
    /// <summary>
    /// Exception Handler Middleware
    /// </summary>
    public class ExceptionMiddleware
    {
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IConfiguration _configuration;
        private readonly RequestDelegate _next;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="next"></param>
        /// <param name="loggerFactory"></param>
        /// <param name="configuration"></param>
        public ExceptionMiddleware(RequestDelegate next, ILoggerFactory loggerFactory, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
            _logger = loggerFactory?.CreateLogger<ExceptionMiddleware>() ?? throw new ArgumentNullException(nameof(loggerFactory));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {


            var serializerSettings = new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                Formatting = Formatting.Indented,
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            };

            var exception = new
            {
                ex.Message,
                ex.StackTrace,
                ex.InnerException
            };

            var exceptionJson = JsonConvert.SerializeObject(exception, serializerSettings);

            context.Response.ContentType = "application/json";

            string detailedExeptionMessage = $"----------Exception---------\nError Code: ERR_Internal_024 ... Error Message: Sorry, Unexpected System Error, Please try after sometime ... Stack Trace {exceptionJson}\n----------Exception---------";
            Log.ForContext("Message", exception.Message)
            .Error(detailedExeptionMessage);

            if (typeof(YouxelException).IsAssignableFrom(ex.GetType()))
            {
                context.Response.StatusCode = (int)HttpStatusCode.OK;

                await context.Response.WriteAsync(new ErrorDetails() { Message = ex.Message }.ToString());
            }
            else if (typeof(UnauthorizedAccessException).IsAssignableFrom(ex.GetType()))
            {
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;

                await context.Response.WriteAsync(new ErrorDetails() { Message = "Unauthorized", 
                                                                       ErrorCode = 401.ToString() }.ToString());
            }
            else
            {
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                await context.Response.WriteAsync(new ErrorDetails()
                {
                    Message = _configuration["Enable_Stack_Trace"] == "TRUE" ? exceptionJson : ex.Message

                }.ToString());
            }
        }
    }
}


