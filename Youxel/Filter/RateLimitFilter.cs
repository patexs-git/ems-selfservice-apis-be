using Youxel.Caching.Redis;
using Youxel.Dtos;
using Youxel.Extensions.Exceptions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace Youxel.Filter
{
    public class RateLimitFilter : IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var _configuration = context.HttpContext.RequestServices.GetService<IConfiguration>();
            var seconds = double.Parse(_configuration["RateLimitFilterExpirySeconds"]);
            var requestTimesPerUser = int.Parse(_configuration["RateLimitFilterRequestsCount"]);

            var ipAddress = context.HttpContext.Request.HttpContext.Connection.RemoteIpAddress.ToString();
            if (string.IsNullOrWhiteSpace(ipAddress))
                throw new Exception("The IP is Null");
            var memoryCacheKey = $"{ipAddress}";
            var rateLimitFilter = RedisCacheHelper.GetT<RateLimitFilterDto>(memoryCacheKey);
            if (rateLimitFilter == null)
            {
                rateLimitFilter = new RateLimitFilterDto(DateTime.UtcNow.AddSeconds(seconds));
                RedisCacheHelper.Set(memoryCacheKey, rateLimitFilter);
            }
            else
            {
                if (rateLimitFilter.Count < requestTimesPerUser)
                {
                    RedisCacheHelper.Delete(memoryCacheKey);

                    if (rateLimitFilter.ExpiryDateTime > DateTime.UtcNow)
                    {
                        rateLimitFilter.Count++;
                    }
                    else
                        rateLimitFilter = new RateLimitFilterDto(DateTime.UtcNow.AddSeconds(seconds));

                    RedisCacheHelper.Set(memoryCacheKey, rateLimitFilter);
                }
                else
                {
                    if (rateLimitFilter.ExpiryDateTime < DateTime.UtcNow)
                        RedisCacheHelper.Delete(memoryCacheKey);
                    context.HttpContext.Response.ContentType = "application/json";
                    context.HttpContext.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;

                    context.HttpContext.Response.WriteAsync(new ErrorDetails()
                    {
                        Success = false,
                        Data = true,
                        IsActive = false,
                        Message = "You reached maximum number of requests"
                    }.ToString());
                }
            }
        }
    }
}
