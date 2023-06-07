using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Youxel.Dtos;
using Youxel.Helpers.ClaimHelper;

namespace SelfService.Api.Controllers.Base
{
    /// <summary>
    /// Base Controller
    /// </summary>
    [Route("Api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class BaseController : ControllerBase
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public BaseController()
        {
            
        }
        /// <summary>
        /// En or Ar
        /// </summary>
        protected Language Language
        {
            get
            {
                var code = Request.Headers.TryGetValue("LanguageCode", out var languageCode).ToString();
                var lang = languageCode.FirstOrDefault()?.ToUpper();
                return lang == "AR" ? Language.Ar : Language.En;
            }
        }

        /// <summary>
        /// Paltform Web,iOS or Android
        /// </summary>
        protected PlatformCode Platform
        {
            get
            {
                var platformCode = Request.Headers.TryGetValue("Platform", out var platform).ToString();
                if (platform == "Web")
                    return PlatformCode.Web;
                if (platform == "ios")
                    return PlatformCode.Ios;
                if (platform == "Android")
                    return PlatformCode.Android;
                return PlatformCode.Web;
            }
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
