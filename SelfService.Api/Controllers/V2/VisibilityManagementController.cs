using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.FeatureManagement.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Api.Helpers;
using SelfService.Domain.DTOS.VisibilityManagement;
using SelfService.Entities.Enum;
using SelfService.Services.Helpers;
using SelfService.Services.Services.VisibilityManagement;
using Youxel.Dtos.RequestAndResponse;
using Youxel.Responses;

namespace SelfService.Api.Controllers.V2
{
    /// <summary>
    ///     Visibility Management Controller
    /// </summary>
    [ApiController]
    [ApiVersion("2.0")]
    [Route("Api/v{version:apiVersion}/[Controller]")]
    [FeatureGate(FeatureFlags.VisibilityFlag)]

    public class VisibilityManagementController : BaseController
    {
        #region Fields

        private readonly IVisibilityManagementService _visibilityManagementService;

        #endregion Fields


        #region Constructors

        /// <summary>
        ///     Constructor
        /// </summary>
        public VisibilityManagementController(IVisibilityManagementService visibilityManagementService)
        {
            _visibilityManagementService = visibilityManagementService;
        }

        #endregion Constructors


        #region Public Methods

        /// <summary>
        ///     Get By Service Id (admin jwt)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <returns></returns>
        [HttpGet("GetByServiceId/{serviceId}")]
        [ProducesResponseType(typeof(GenericGlobalResponse<VisibilityDetailDto>), (int) HttpStatusCode.OK)]
        public async Task<IActionResult> GetByServiceId(Guid serviceId)
        {
            var result = await _visibilityManagementService.GetByServiceId(serviceId, Language);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        ///     Add visibility By Categories (expect "Employee") (admin jwt)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="categories">
        /// valid Values of gender "all", "male" or "female".
        /// valid Values of erp "all", "yes" or "no".
        /// valid Values of Grade "all"or "1" to "16".
        /// valid Values of Nationality "all", "saudi", "nonsaudi".
        /// valid Values of Domain "all", "Gazt", "Dazit", "GA".
        /// </param>
        /// <returns></returns>
        [HttpPost("AddCategories/{serviceId}")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), (int) HttpStatusCode.OK)]
        public async Task<IActionResult> AddCategories(Guid serviceId, [FromBody] VisibilityValueDto[] categories)
        {
            categories ??= new VisibilityValueDto[0];
            //remove Employee and BlackList categories and WhiteList
            categories = categories.Where(t => t.VisibilityCode != VisibilityManagementEnum.Employee && t.VisibilityCode != VisibilityManagementEnum.BlackList && t.VisibilityCode != VisibilityManagementEnum.WhiteList).ToArray();
            var result = await _visibilityManagementService.AddRange(serviceId, categories);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        ///     Add visibility to Employees (All "all" or special Employees) (admin jwt)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="values">"all" or Ids of users separated by ',' char</param>
        /// <returns></returns>
        [HttpPost("AddEmployees/{serviceId}")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), (int) HttpStatusCode.OK)]
        public async Task<IActionResult> AddEmployees(Guid serviceId, [FromBody] string values)
        {
            var dto = new VisibilityValueDto
            {
                VisibilityCode = VisibilityManagementEnum.Employee,
                VisibilityValue = !(string.IsNullOrEmpty(values) || string.IsNullOrWhiteSpace(values))
                    ? values
                    : VisibilityStaticValues.VisibilityDefaultValue
            };
            var result = await _visibilityManagementService.AddRange(serviceId, dto);
            return Ok(new ApiResponse(result));
        }
        
        /// <summary>
        ///     Add visibility BlackList to Employees (None "none" or special Employees) (admin jwt)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="values">"all" or Ids of users separated by ',' char</param>
        /// <returns></returns>
        [HttpPost("AddBlackListEmployees/{serviceId}")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), (int) HttpStatusCode.OK)]
        public async Task<IActionResult> AddBlackListEmployees(Guid serviceId, [FromBody] string values)
        {
            var dto = new VisibilityValueDto
            {
                VisibilityCode = VisibilityManagementEnum.BlackList,
                VisibilityValue = !(string.IsNullOrEmpty(values) || string.IsNullOrWhiteSpace(values))
                    ? values
                    : VisibilityStaticValues.VisibilityBlackListDefaultValue
            };
            var result = await _visibilityManagementService.AddRange(serviceId, dto);
            return Ok(new ApiResponse(result));
        }


        /// <summary>
        ///     Add visibility WhiteList to Employees (None "none" or special Employees) (admin jwt)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="values">"all" or Ids of users separated by ',' char</param>
        /// <returns></returns>
        [HttpPost("AddWhiteListEmployees/{serviceId}")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> AddWhiteListEmployees(Guid serviceId, [FromBody] string values)
        {
            var dto = new VisibilityValueDto
            {
                VisibilityCode = VisibilityManagementEnum.WhiteList,
                VisibilityValue = !(string.IsNullOrEmpty(values) || string.IsNullOrWhiteSpace(values))
                    ? values
                    : VisibilityStaticValues.VisibilityWhiteListDefaultValue
            };
            var result = await _visibilityManagementService.AddRange(serviceId, dto);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        ///     Add visibility to Employees  (BasicAuthentication)
        /// </summary>
        /// <param name="visibilityCode"></param>
        /// <param name="users">List of users Ids</param>
        /// <returns></returns>
        [HttpPost("AddEmployeesWithVisibilityCode/{visibilityCode}")]
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), (int) HttpStatusCode.OK)]
        public async Task<IActionResult> AddEmployeesWithVisibilityCode(string visibilityCode, [FromBody] VisibilityEmployeesListDto users)
        {
            var result = await _visibilityManagementService.AddEmployeesWithVisibilityCode(visibilityCode, users.UsernamesList);
            return Ok(new ApiResponse(result));
        }
        /// <summary>
        ///     Add visibility to Employees  (admin jwt)
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="userIds">List of users Ids</param>
        /// <returns></returns>
        [HttpPost("AddEmployeesById/{serviceId}")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), (int) HttpStatusCode.OK)]
        public async Task<IActionResult> AddEmployeesById(Guid serviceId, [FromBody] List<string> userIds)
        {
            var result = await _visibilityManagementService.AddEmployeesById(serviceId, userIds);
            return Ok(new ApiResponse(result));
        }

        #endregion Public Methods


        #region Private Methods

        #endregion Private Methods
    }
}