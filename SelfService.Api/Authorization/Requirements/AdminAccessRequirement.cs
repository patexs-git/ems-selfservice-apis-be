using Microsoft.AspNetCore.Authorization;

namespace SelfService.Api.Authorization.Requirements
{
    public class AdminRequestAccessRequirement : IAuthorizationRequirement
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public AdminRequestAccessRequirement()
        {

        }
    }
}
