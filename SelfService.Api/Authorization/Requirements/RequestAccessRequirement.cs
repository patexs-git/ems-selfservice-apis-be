
using Microsoft.AspNetCore.Authorization;

namespace SelfService.Api.Authorization.Requirements
{
    /// <summary>
    ///  Request Access Requirement
    /// </summary>
    public class RequestAccessRequirement : IAuthorizationRequirement
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public RequestAccessRequirement()
        {
            
        }
    }
}
