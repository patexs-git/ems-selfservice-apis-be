using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SelfService.Api.Controllers.Base;
using SelfService.Services.Services.RequestCommentsService;
using SelfService.Services.Services.RequestCommentsService.Dto;
using SelfService.Services.Services.RequestServices.Dto.Bpm;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    /// <summary>
    /// Request Comments Controller
    /// </summary>
    public class RequestCommentsController : BaseController
    {
        private readonly IRequestCommentService _requestCommentService;
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Constructor
        /// </summary>
        public RequestCommentsController(IRequestCommentService requestCommentService, IConfiguration configuration)
        {
            _requestCommentService = requestCommentService;
            _configuration = configuration;

        }


        /// <summary>
        /// Get By Id (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var result = await _requestCommentService.GetByIdAsync(id);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get By Request Id (ex: CER-1227)  (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("{requestId}")]
        public async Task<IActionResult> GetByRequestIdAsync(string requestId)
        {
            var userName = GetUserClaimByValue("user");
            var role = GetUserClaimByValue("http://schemas.microsoft.com/ws/2008/06/identity/claims/role");
            var isAdmin = !string.IsNullOrEmpty(role) && role.Equals("Admin");
            var result = await _requestCommentService.GetByRequestIdAsync(requestId, userName, isAdmin);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get All Comments For All Users (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _requestCommentService.GetAllAsync();
            return Ok(new ApiResponse(result));
        }


        /// <summary>
        /// Add Comment (Portal JWT)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] AddRequestCommentDto dto)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var role = GetUserClaimByValue("http://schemas.microsoft.com/ws/2008/06/identity/claims/role");
            var isAdmin = !string.IsNullOrEmpty(role) && role.Equals("Admin");
            var result = await _requestCommentService.AddCommentAsync(dto, userEmail,isAdmin);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Update Request  (Basic Authentication - Used By BPM)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [HttpPost]

        public async Task<IActionResult> AddBpmCommentAsync([FromBody] AddBpmRequestCommentDto dto)
        {
            return Ok(new ApiResponse(await _requestCommentService.AddBpmCommentAsync(dto)));
        }


        /// <summary>
        /// Update  (Portal JWT)
        /// </summary>
        /// <param name="model">Object content</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(AddRequestCommentDto model)
        {
            var userName = GetUserClaimByValue("user");
            var role = GetUserClaimByValue("http://schemas.microsoft.com/ws/2008/06/identity/claims/role");
            var isAdmin = !string.IsNullOrEmpty(role) && role.Equals("Admin");
            var result = await _requestCommentService.UpdateCommentAsync(model, userName, isAdmin);
            return Ok(new ApiResponse(result));
          
        }
        /// <summary>
        /// Remove  by id  (Portal JWT)
        /// </summary>
        /// <param name="id">PK</param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var result = await _requestCommentService.DeleteAsync(id);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Soft Remove by id (Portal JWT)
        /// </summary>
        /// <param name="id">PK</param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSoftAsync(Guid id)
        {
            var result = await _requestCommentService.SoftDeleteAsync(id);
            return Ok(new ApiResponse(result));
        }
    }
}
