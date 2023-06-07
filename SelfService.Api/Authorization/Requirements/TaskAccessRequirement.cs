using Microsoft.AspNetCore.Authorization;

namespace SelfService.Api.Authorization.Requirements
{
    /// <summary>
    /// Task Access Requirement
    /// </summary>
    public class TaskAccessRequirement : IAuthorizationRequirement
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public TaskAccessRequirement()
        {
            
        }
    }
}
