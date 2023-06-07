using System.Collections.Generic;
using Youxel.Dtos;
using Youxel.Dtos.RequestAndResponse;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Claims;
using Youxel.BaseServices.Models;
using Youxel.Helpers;
using Youxel.Helpers.ClaimHelper;
using Youxel.Responses;

namespace Youxel
{
    public abstract class IJusoorController : ControllerBase
    {
        protected Language Language
        {
            get
            {
                var LanguageCode = Request.Headers.TryGetValue("LanguageCode", out var languageCode).ToString();
                var lang = languageCode.FirstOrDefault().ToUpper();
                return lang == "AR" ? Language.Ar : Language.En;
            }
        }

        protected PlatformCode Platform
        {
            get
            {
                var platformCode = Request.Headers.TryGetValue("Platform", out var platform).ToString();
                if (platform == "Web")
                    return PlatformCode.Web;
                if (platform == "iOS")
                    return PlatformCode.Ios;
                if (platform == "Android")
                    return PlatformCode.Android;
                return PlatformCode.Web;
            }
        }


        protected OkObjectResult Success()
        {
            var result = new GlobalResponse().SuccessResult();
            return new OkObjectResult(result);
        }
        protected OkObjectResult Success(ServiceOutput data)
        {
            return new OkObjectResult(new ApiResponse(data));
        }

        protected OkObjectResult Success(object data, string successMessage = null)
        {
            var result = new GlobalResponse().SuccessResult(data, successMessage);
            return new OkObjectResult(result);
        }

        protected ErrorObjectResult Error(string errorMessage, string errorCode)
        {
            var errorMessages = Helpers.CustomError.IJusoorErrorHelper.GetErrorDetailsByMessageId(errorCode) ?? new List<string>
            {
                "Server returns not mapped error code  " + errorCode, "الخادم يرسل رمز خطأ غير معروف  " + errorCode
            };
            var result = new GlobalResponse().ErrorResult(Language == Language.En ? errorMessages[0] : errorMessages[1], errorCode);

            return new ErrorObjectResult(500, result);
        }

        protected ErrorObjectResult InternalError(string errorMessage, string errorCode)
        {
            var errorMessages = Helpers.CustomError.IJusoorErrorHelper.GetErrorDetailsByMessageId(errorCode) ?? new List<string>
            {
                "Server returns not mapped error code  " + errorCode, "الخادم يرسل رمز خطأ غير معروف  " + errorCode
            };
            var result = new GlobalResponse().ErrorResult(Language == Language.En ? errorMessages[0] : errorMessages[1], errorCode);

            return new ErrorObjectResult(200, result);
        }
        protected ErrorObjectResult Error(string errorCode, int statusCode)
        {
            var errorMessages = Helpers.CustomError.IJusoorErrorHelper.GetErrorDetailsByMessageId(errorCode) ?? new List<string>
            {
                "Server returns not mapped error code  " + errorCode, "الخادم يرسل رمز خطأ غير معروف  " + errorCode
            };
            var result = new GlobalResponse().ErrorResult(Language == Language.En ? errorMessages[0] : errorMessages[1], errorCode);

            return new ErrorObjectResult(statusCode, result);
        }

        [NonAction]
        public string GetUserData()
        {
            var user = ClaimHelper.GetUserFromClaims(User.Identity as ClaimsIdentity);
            string userEmail = user.emailAddress;
            return userEmail;
        }

        [NonAction]
        public string GetUserClaimByValue(string key)
        {
            var claim = ClaimHelper.GetClaim(User.Identity as ClaimsIdentity, key);
            return claim;
        }
      
    }
}