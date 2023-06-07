using System;
using System.Linq;
using System.Threading.Tasks;
using Youxel.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Youxel.Middlewares
{
    public class ReadRequestIdMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;

        private readonly IServiceProvider _serviceProvider;

        public ReadRequestIdMiddleware(RequestDelegate next, IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;

            _serviceProvider = serviceProvider;
        }

        public async Task Invoke(HttpContext context)
        {

            string requestId = context.Request.Headers["stc-request-id"].Select(x=>x).FirstOrDefault();
            requestId = string.IsNullOrEmpty(requestId) ? $"{Guid.NewGuid()}-Auto":requestId;

            context.Items["stc-request-id"] = requestId;
//            if (!string.IsNullOrEmpty(requestId))
//            {
//
//                context.Items["stc-request-id"] = requestId;
//
//            }

            //if (!string.IsNullOrEmpty(requestId))
            //{
            //    session.RequestId = requestId;
            //}


            await _next(context);
        }
    }
}