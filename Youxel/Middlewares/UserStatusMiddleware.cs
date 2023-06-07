using Youxel.Dtos.RequestAndResponse;
using Youxel.Extensions.Exceptions;
using Youxel.Helpers.HttpClientHelper.InternalHelper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Youxel.Helpers;
using Youxel.Caching.Redis;
using Youxel.Dtos.UserManager.ProfileDto;
using Youxel.Helpers.Regex;

namespace Youxel.Middlewares
{
    public class UserStatusMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private readonly IServiceProvider _serviceProvider;

        public UserStatusMiddleware(RequestDelegate next, IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
            _serviceProvider = serviceProvider;
        }


        public async Task Invoke(HttpContext context)
        {
            // Don't delete this part
            //------------------------------
            //var urlToIgnore = new List<string>() {
            //    "/api/tasks/addtask", "/api/tasks/addsystemtask",
            //    "/api/request/updaterequest", "/api/request/addbpmrequestattachment",
            //    "/api/notification/sendnotification",
            //    "/api/template/gettemplateaspdf", "/api/template/gettemplate",
            //    "/api/template/gettemplatelink",
            //    "/api/template/gettemplatepdf/base64",
            //    "/api/Value/bpm",
            //    "/api/UserProfile/GetUserStatus",
            //    "/api/UserInfo/GetUserImageByUserId",
            //    "/api/Template/GetTemplateDocx/Base64"
            //};
            //urlToIgnore = urlToIgnore.Select(x => x = x.ToLower()).ToList();
            //var currnetPath = context.Request.Path.ToString();
            //if (urlToIgnore.Contains(currnetPath.ToLower()))
            //{
            //    await _next(context);
            //}
            //else
            //{
            //    var platform = context.Request.Headers["Platform"].FirstOrDefault()?.ToLower();
            //    if (platform == "web" || platform == "android" || platform == "ios")
            //    {

            //        try
            //        {
            //            var internalHttpClient = (IInternalHttpClient)_serviceProvider.GetRequiredService(typeof(IInternalHttpClient));

            //            var languageCode = context.Request.Headers["LanguageCode"].ToString().Split(',').FirstOrDefault().ToLower();

            //            var response = await internalHttpClient.Get<GenericGlobalResponse<bool>>(_configuration["InternalServicesUrls:GetUserStatus"], languageCode=="en"? Dtos.Language.En : Dtos.Language.Ar);

            //            var isActive = response?.Data;

            //            if (isActive == true)
            //            {
            //                await _next(context);
            //            }
            //            else
            //            {
            //                await HandleUserStatusAsync(context);
            //            }
            //        }
            //        catch (UnauthorizedAccessException e)
            //        {
            //            await HandleUnAuthorizedStatus(context);
            //        }
            //    }
            //    else
            //    {
            //        await _next(context);
            //    }
            //}

            var claimHelper = (IClaimHelper)_serviceProvider.GetService(typeof(IClaimHelper));

            if (claimHelper != null && claimHelper.User != null && claimHelper.User?.emailAddress != null)
            {
                var user = RedisCacheHelper.GetT<FullProfileDto>(Regex.GetUserId(claimHelper.User.emailAddress).ToLower());

                // if user not in cache
                if (user == null)
                {
                    await _next(context);
                }
                else
                {
                    if (user.IsActive)
                    {
                        await _next(context);
                    }
                    else
                    {
                        await HandleUserStatusAsync(context);
                    }
                }
            }
            else
            {
                await _next(context);
            }
        }

        // Don't delete this part
        //------------------------------
        private Task HandleUnAuthorizedStatus(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;

            return context.Response.WriteAsync(new ErrorDetails()
            {
                Success = false,
                IsActive = false,
            }.ToString());
        }


        private Task HandleUserStatusAsync(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.Forbidden;

            return context.Response.WriteAsync(new ErrorDetails()
            {
                Success = false,
                IsActive = false,
            }.ToString());

            #region commented
            //Stream responseBody = context.Response.Body;
            //try
            //{
            //    using (var memStream = new MemoryStream())
            //    {
            //        context.Response.Body = memStream;

            //        await _next(context);

            //        //get string from response body stream
            //        string responseBodyContent = new StreamReader(memStream).ReadToEnd();

            //        //serialize and update response
            //        var json = JsonConvert.DeserializeObject<GlobalResponse>(responseBodyContent);
            //        // UPDATE RESPONSE
            //        json.IsActive = true; //TODO: Get IsActive From appsetting.json >> DATABASE [UserEntity]
            //        // END UPDATE RESPONSE
            //        responseBodyContent = JsonConvert.SerializeObject(json);

            //        // convert new body content to stream
            //        byte[] byteArray = Encoding.UTF8.GetBytes(responseBodyContent);
            //        MemoryStream updatedStream = new MemoryStream(byteArray);

            //        // copy new stream to originalBody
            //        await updatedStream.CopyToAsync(responseBody);
            //    }
            //}
            //finally
            //{
            //    context.Response.Body = responseBody;
            //}
            #endregion
        }

    }
}
