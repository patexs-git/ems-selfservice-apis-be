using Youxel.Helpers;
using Microsoft.AspNetCore.Http;
using Serilog.Context;
using System;
using System.Threading.Tasks;

namespace Youxel.Middlewares
{
    public class SerilogRequestLogger
    {
        readonly RequestDelegate _next;

        public SerilogRequestLogger(RequestDelegate next)
        {
            if (next == null) throw new ArgumentNullException(nameof(next));
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            if (httpContext == null) throw new ArgumentNullException(nameof(httpContext));

           var requestId= httpContext.Items["stc-request-id"]?.ToString();
            // Push the user name into the log context so that it is included in all log entries

            if (!string.IsNullOrEmpty(requestId))
            {
                LogContext.PushProperty("stc-request-id", requestId);

            }
         
            await _next(httpContext);
        }
    }
}
