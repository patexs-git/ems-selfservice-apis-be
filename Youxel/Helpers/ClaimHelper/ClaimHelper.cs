using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Youxel.Dtos;

namespace Youxel.Helpers.ClaimHelper
{
    /// <summary>
    /// Claim Helper
    /// </summary>
    public class ClaimHelper : IClaimHelper
    {
        private readonly IHttpContextAccessor _httpContextAccessor;


        public ClaimHelper(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            User  = GetUserFromClaims(_httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity);
        }
        public UserInfoClaimsDto User { get; set; }
        /// <summary>
        /// Get Claim
        /// </summary>
        /// <param name="identity"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string GetClaim(ClaimsIdentity identity, string type)
        {
            return identity.Claims.Where(c => c.Type == type).Select(c => c.Value).FirstOrDefault();
        }



        /// <summary>
        /// Get User Claims
        /// </summary>
        /// <param name="identity"></param>
        /// <returns></returns>
        public static UserInfoClaimsDto GetUserFromClaims(ClaimsIdentity identity)
        {
            var oid = "http://schemas.microsoft.com/identity/claims/objectidentifier";

            if (identity == null) return null;
            UserInfoClaimsDto userAccount = new UserInfoClaimsDto();

            userAccount.fullName = GetClaim(identity, "name");
            userAccount.password= GetClaim(identity, "password");
            userAccount.userId = GetClaim(identity, oid);
            if (GetClaim(identity, "preferred_username") != null)
            {
                userAccount.emailAddress = GetClaim(identity, "preferred_username");
            }

            else
            {
                if (GetClaim(identity, "unique_name") != null)
                {
                    userAccount.emailAddress = GetClaim(identity, "unique_name");
                }
                else
                {
                    userAccount.emailAddress = GetClaim(identity, "upn");
                }
            }

            return userAccount;
        }
    }
}
