using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SelfService.Api.Authorization.Requirements;
using SelfService.Domain.Abstraction;
using SelfService.Entities.Entities;
using Youxel.BusinessMessages;
using Youxel.Exceptions;
using Youxel.Helpers.Regex;
using Task = System.Threading.Tasks.Task;

namespace SelfService.Api.Authorization.Handlers
{
    /// <summary>
    /// Request Access Authorization Handler
    /// </summary>
    public class RequestAccessAuthorizationHandler : AuthorizationHandler<RequestAccessRequirement>
    {
        private readonly ILogger<RequestAccessAuthorizationHandler> _logger;
        private readonly IIRequestRepository _requestRepository;
        private readonly ITaskRepository _taskRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="httpContextAccessor"></param>
        /// <param name="requestRepository"></param>
        /// <param name="logger"></param>
        /// <param name="taskRepository"></param>
        /// <param name="configuration"></param>
        public RequestAccessAuthorizationHandler(IHttpContextAccessor httpContextAccessor, IIRequestRepository requestRepository, ILogger<RequestAccessAuthorizationHandler> logger, ITaskRepository taskRepository, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor;
            _requestRepository = requestRepository;
            _logger = logger;
            _taskRepository = taskRepository;
            _configuration = configuration;
        }
        /// <summary>
        /// Handle Request Access Requirement
        /// </summary>
        /// <param name="context"></param>
        /// <param name="requirement"></param>
        /// <returns></returns>
        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, RequestAccessRequirement requirement)
        {
            if (context.User == null)
            {
                return;
            }
            var claims = _httpContextAccessor.HttpContext.User;
            var email = claims?.FindFirst(t => t.Type == "user")?.Value;
            email = email + _configuration["MailDomainName"]; 
            var routeData = _httpContextAccessor.HttpContext.GetRouteData();
            var requestId = routeData?.Values["id"]?.ToString();
            var isRequester = await IsRequester(email, requestId);

            //_logger.LogInformation($"Email At Request Policy: {email}");
            //_logger.LogInformation($"RequestId At Request Policy: {requestId}");
            //_logger.LogInformation($"Is Requester At Request Policy: {isRequester}");
            if (isRequester)
            {
                context.Succeed(requirement);
                return;
            }

            var hasTookAction = await HasTakeAction(email, requestId);
            if (hasTookAction)
            {
                context.Succeed(requirement);
            }

            else
            {
                var message = SystemMessages.GetErrorMessage("ERR_Internal_24");
                throw new UnAuthorizedResourceAccessException(message);
            }



        }

        /// <summary>
        /// Check If The User Is The Requester
        /// </summary>
        /// <param name="email"></param>
        /// <param name="requestId"></param>
        /// <returns></returns>
        private async Task<bool> IsRequester(string email, string requestId)
        {
            try
            {
                // if he is  requester so his email should be equal to created by email
                // if not so he is not the requester so go to condition 2 to check if he has taken action on the request
                var isRequester =
                    await _requestRepository.FirstOrDefaultAsync(x => x.RequestOrder == requestId && (x.UserId == Regex.GetUserId(email) || x.CreatedForUserId == Regex.GetUserId(email)));
                if (isRequester != null)
                {
                    return true;
                }
                return false;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
            
        }

  

        /// <summary>
        /// Check If The User Has Take Action On Request
        /// </summary>
        /// <param name="email"></param>
        /// <param name="requestId"></param>
        /// <returns></returns>
        private async Task<bool> HasTakeAction(string email, string requestId)
        {
            var request = await _requestRepository.GetSingleAsync(x => x.RequestOrder == requestId, x => new Request
            {
                Id = x.Id
            });
            var completedTasks =
                await _taskRepository.FindAllAsync(x => x.RequestId == request.Id && x.IsCompleted);
            if (completedTasks.Any(x => x.TaskOnUserId == Regex.GetUserId(email)))
            {
                return true;
            }
            
            return false;
        }
    }
}
