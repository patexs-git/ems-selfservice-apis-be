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
using SelfService.Integration.Repositories.BpmRepository;
using Youxel.BusinessMessages;
using Youxel.Exceptions;

namespace SelfService.Api.Authorization.Handlers
{
    /// <summary>
    /// Task Access Handler
    /// </summary>
    public class TaskAccessAuthorizationHandler : AuthorizationHandler<TaskAccessRequirement>
    {
        private readonly ILogger<TaskAccessAuthorizationHandler> _logger;
        private readonly IBpmRepository _bpmRepository;
        private readonly ITaskRepository _taskRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="bpmRepository"></param>
        /// <param name="httpContextAccessor"></param>
        /// <param name="taskRepository"></param>
        /// <param name="logger"></param>
        /// <param name="configuration"></param>
        public TaskAccessAuthorizationHandler(IBpmRepository bpmRepository, IHttpContextAccessor httpContextAccessor, ITaskRepository taskRepository, ILogger<TaskAccessAuthorizationHandler> logger, IConfiguration configuration)
        {
            _bpmRepository = bpmRepository;
            _httpContextAccessor = httpContextAccessor;
            _taskRepository = taskRepository;
            _logger = logger;
            _configuration = configuration;
        }
        /// <summary>
        /// Handle Request Access Requirement
        /// </summary>
        /// <param name="context"></param>
        /// <param name="requirement"></param>
        /// <returns></returns>
        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, TaskAccessRequirement requirement)
        {
            if (context.User == null)
            {
                return;
            }
            var claims = _httpContextAccessor.HttpContext.User;
            var email = claims?.FindFirst(t => t.Type == "user")?.Value;
            email = email + _configuration["MailDomainName"];
            var routeData = _httpContextAccessor.HttpContext.GetRouteData();
            var bpmTaskId = routeData?.Values["bpmTaskId"]?.ToString();

            //_logger.LogInformation($"Email At Task Policy: {email}");
            //_logger.LogInformation($"BpmTaskId At Task Policy: {bpmTaskId}");

            var hasTasks = await HasTasks(email, bpmTaskId);
            if (hasTasks)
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
        /// Check If The User Has Tasks On This Request
        /// </summary>
        /// <param name="email"></param>
        /// <param name="bpmTaskId"></param>
        /// <returns></returns>
        private async Task<bool> HasTasks(string email, string bpmTaskId)
        {
            var task = await _taskRepository.GetSelectAsync(x => x.BpmTaskId == bpmTaskId, s => new
            {
                RequestOrder = s.Request.RequestOrder
            });
            if (!task.Any())
            {
                throw new EntityNotFoundException(bpmTaskId);
            }
            var request = task.ToList().FirstOrDefault();
            var response = await _bpmRepository.GetTasksCountByRequestId(email, request?.RequestOrder);
            if (response != null)
            {
                if (Convert.ToInt32(response.TotalTasksCount) > 0)
                {
                    return true;
                }
                return false;
            }

            throw new BusinessException("Bpm Can't Be Reached To Get Task Details");

        }
    }
}
