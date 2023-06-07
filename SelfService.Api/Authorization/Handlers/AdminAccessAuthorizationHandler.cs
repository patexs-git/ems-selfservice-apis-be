using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using SelfService.Api.Authorization.Requirements;

namespace SelfService.Api.Authorization.Handlers
{
    /// <summary>
    /// Admin Access Handler
    /// </summary>
    public class AdminAccessAuthorizationHandler : AuthorizationHandler<AdminRequestAccessRequirement>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="httpContextAccessor"></param>
        public AdminAccessAuthorizationHandler(IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
        }
        /// <summary>
        /// Handle Request Access Requirement
        /// </summary>
        /// <param name="context"></param>
        /// <param name="requirement"></param>
        /// <returns></returns>
        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, AdminRequestAccessRequirement requirement)
        {
            if (context.User == null)
            {
                return;
            }
            var claims = _httpContextAccessor.HttpContext.User;
            var role = claims?.FindFirst(t => t.Type == ClaimTypes.Role);
            var roleKey = _configuration["Roles:Admin"];
            if (role?.Value.ToLower() == roleKey.ToLower())
            {
                context.Succeed(requirement);
            }

        }
    }
}
