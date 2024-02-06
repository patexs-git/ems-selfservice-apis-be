using Youxel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SelfService.Api.Controllers.Base;
using SelfService.Services.Services.SelfServicesService;
using Youxel.Responses;
using SelfService.Services.Services.SelfServicesService.Dto;
using Swashbuckle.AspNetCore.Annotations;
using Youxel.BaseServices.Models;
using Youxel.Pagination;
using Youxel.Dtos.RequestAndResponse;
using SelfService.Services.Services.PrintServicesService;
using SelfService.Services.Services.PrintServicesService.ServiceFactory;
using Microsoft.Extensions.Configuration;
using SelfService.Services.Services.ServiceFieldsVisibilityManagement;
using SelfService.Domain.DTO.Service.ServiceAvailability;

namespace SelfService.Api.Controllers
{
    /// <summary>
    /// Self Service Controller
    /// </summary>
    [Route("Api/[Controller]")]
    [Authorize]
    [ApiController]
    public class SelfServicesController : BaseController
    {
        private readonly ISelfServicesService _selfServices;
        private readonly IServiceFactory _serviceFactory;
        private readonly IConfiguration _configuration;
        private readonly IServiceFieldsVisibilityManagementService _serviceFieldsVisibilityManagementService;
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="selfServices"></param>
        /// <param name="printServicesService"></param>
        public SelfServicesController(ISelfServicesService selfServices, IServiceFactory serviceFactory, IConfiguration configuration, IServiceFieldsVisibilityManagementService serviceFieldsVisibilityManagementService)
        {
            _selfServices = selfServices;
            _serviceFactory = serviceFactory;
            _configuration = configuration;
            _serviceFieldsVisibilityManagementService= serviceFieldsVisibilityManagementService;
        }

        /// <summary>
        /// Get By Id  (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(GenericGlobalResponse<AdminServiceDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var result = await _selfServices.GetByIdAsync(id);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Request Service Form (Calling Form builder) (Portal JWT)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("RequestService/{id}")]
        public async Task<IActionResult> RequestService(Guid id,bool isEditMode)
        {
            var userId = GetUserClaimByValue("user");
            var userEmail = userId + _configuration["MailDomainName"];
            var serviceForm = await _selfServices.GetServiceForm(userEmail, id, isEditMode);
            return Ok(new ApiResponse(serviceForm));
        }


        /// <summary>
        /// Request Service Additional Form (Calling Form builder) (Portal JWT) 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("RequestServiceAdditionalForm/{id}")]
        public async Task<IActionResult> RequestServiceAdditionalForm(Guid id)
        {
            var serviceForm = await _selfServices.GetServiceAdditionalForm(GetUserData(), id);

            return Ok(new ApiResponse(serviceForm));
        }

        /// <summary>
        /// Get All Services By Category Id (Portal JWT)
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        [HttpGet("GetAllByCategoryId/{categoryId}")]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<ServiceDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllByCategoryIdAsync(Guid categoryId)
        {
            var userId = GetUserClaimByValue("user");
            var userEmail = userId + _configuration["MailDomainName"];
            var result = await _selfServices.GetAllByCategoryIdAsync(userId, Platform, categoryId, userEmail);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Visible Service (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetVisibleServices")]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<ServiceDto>>), (int)HttpStatusCode.OK)]
        [Obsolete]
        public async Task<IActionResult> GetVisibleServicesAsync()
        {
            var userId = GetUserClaimByValue("user");
            var userEmail = userId + _configuration["MailDomainName"];
            var result = await _selfServices.GetVisibleServicesAsync(userEmail);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Visible Service (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("IsServiceVisible/{id}")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> IsServiceVisibleAsync(Guid id)
        {
            var userId = GetUserClaimByValue("user");
            var userEmail = userId + _configuration["MailDomainName"];
            var result = await _selfServices.IsServiceVisibleAsync(id, userEmail); 
           
            return Ok(new ApiResponse(result));
        }
        /// <summary>
        /// Get All Services By Category Id in Admin (Admin JWT)
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        [Authorize(Policy = "IsAdmin")]
        [HttpGet("GetAllByCategoryIdInAdmin/{categoryId}")]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<ServiceDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllByCategoryIdInAdminAsync(Guid categoryId)
        {
            var userId = GetUserClaimByValue("user");
            var result = await _selfServices.GetAllByCategoryIdInAdminAsync(userId, Platform, categoryId);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get User Favorite Services (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetUserFavoriteServices")]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<ServiceDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserFavoriteServicesAsync()
        {
            var userId = GetUserClaimByValue("user");
            var userEmail = userId + _configuration["MailDomainName"];
            var result = await _selfServices.GetUserFavoriteServicesAsync(userId, userEmail);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get User Common Services (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetCommonServices")]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<CommonServiceDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetCommonServicesAsync()
        {
            var result = await _selfServices.GetCommonServicesAsync();
            return Ok(new ApiResponse(result));
        }


        /// <summary>
        /// Get All Services (Portal JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAll")]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<ServiceDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _selfServices.GetAllAsync(Platform);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get All Parent Services For Admin (Admin JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAllForAdmin")]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<ServiceDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetParentServicesForAdmin()
        {
            var result = await _selfServices.GetParentServicesForAdmin(Platform);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Sub Services By Parent Service Id (Portal JWT)
        /// </summary>
        /// <param name="parentServiceId"></param>
        /// <returns></returns>
        [HttpGet("GetSubServicesByServiceId/{parentServiceId}")]
        [ProducesResponseType(typeof(GenericGlobalResponse<SubServicesDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetSubServicesByServiceIdAsync(Guid parentServiceId)
        {
            var userId = GetUserClaimByValue("user");
            var result = await _selfServices.GetSubServicesByServiceIdAsync(parentServiceId ,userId ,Platform);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get All Sub Services (Active / InActive) By Parent Service Id For Admin  (Admin JWT)
        /// </summary>
        /// <param name="parentServiceId"></param>
        /// <returns></returns>
        [HttpGet("GetAllSubServicesByServiceId/{parentServiceId}")]
        [ProducesResponseType(typeof(GenericGlobalResponse<SubServicesDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllSubServicesByServiceIdAsync(Guid parentServiceId)
        {
            var result = await _selfServices.GetAllSubServicesByServiceIdAsync(parentServiceId, Platform);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// GetAll Data paged (Admin JWT)
        /// </summary>
        /// <param name="filter">Filter responsible for search and sort "Admin", when sort by parent use "ParentService.NameEn" or "ParentService.NameAr"</param>
        /// <returns></returns>
        [HttpPost("GetAllPaged")]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<ServiceDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllPagedAsync([FromBody] BaseParam<ServiceFilter> filter)
        {
            var result = await _selfServices.GetAllPagedAsync( filter);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Service Statistics (Admin JWT)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("GetServiceStatistics")]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<StatusObjectDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetServiceStatisticsAsync([FromBody]ServiceStatisticsDto dto)
        {
            var result = await _selfServices.GetServiceStatistics(dto);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Validate Service (Check if Service Contains requests not completed) (Portal JWT)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("ValidateService/{id}")]
        public async Task<IActionResult> ValidateService(Guid id)
        {
            var result = await _selfServices.ValidateService(id,Platform);
            return Ok(new ApiResponse(result));
        }
        /// <summary>
        /// Search by a keyword (optional) (Portal JWT)
        /// </summary>
        /// <param name="keyword">if null will return all</param>
        /// <param name="paginationObject"></param>
        /// <returns>list of services</returns>
        [HttpPost("Search")]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<ServiceDto>>), 200)]
        public async Task<IActionResult> Search(string keyword, PaginationObject paginationObject)
        {
            var platform = Request.Headers["Platform"].ToString();
            var userId = GetUserClaimByValue("user");
            var userEmail = userId + _configuration["MailDomainName"];
            var result = await _selfServices.Search(keyword, paginationObject, platform, userEmail);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Update  (Admin JWT)
        /// </summary>
        /// <param name="model">Object content</param>
        /// <returns></returns>
        [HttpPut("Update")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), 200)]
        public async Task<IActionResult> UpdateAsync([FromBody]AddServiceDto model)
        {
            model.NameAr = model.DescriptionAr;
            model.NameEn = model.DescriptionEn;

            var result = await _selfServices.UpdateAsync(model);
            return Ok(new ApiResponse(result));
        }
        /// <summary>
        /// UpdateStatus (Admin JWT)
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPut("UpdateStatus")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), 200)]
        public async Task<IActionResult> ChangeServiceStatusAsync([FromBody] ChangeStatusDto model)
        {
            var result = await _selfServices.ChangeServiceStatusAsync(model);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        ///  Get Service Request Details As Pdf (portal JWT)
        /// </summary>
        /// <param name="serviceRequestPayload"></param>
        /// <param name="serviceName"></param>
        /// <returns></returns>
        [HttpPost("services/request-details/pdf")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), 200)]
        public async Task<IActionResult> ExportServiceRequestDetailsAsPdf([FromBody] object serviceRequestPayload, string serviceName)
        {

            var result = await _serviceFactory.ExportServiceRequestDetailsAsPdf(serviceName,serviceRequestPayload);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Services With Requests Count Statics Reports , return Excel base64 in Admin (Admin JWT)
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="sortOrder"></param>
        /// <returns></returns>
        [HttpPost("export-service-requests-statics")]
        [Authorize(Policy = "IsAdmin")]

        public async Task<IActionResult> GetServiceWithRequestsCountAsync([FromBody] ServicesWithRequestCountFilterDto filter, string sortOrder)
        {
            var result = await _selfServices.GetServiceWithRequestsCount(filter,sortOrder);

            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Services With Requests Count Paged List ,Statics Reports in Admin (Admin JWT)
        /// </summary>
        /// <param name="filter"></param>IsServiceVisible
        /// <param name="pageSize"></param>
        /// <param name="pageNum"></param>
        /// <param name="sortOrder"></param>
        /// <returns></returns>
        [HttpPost("service-requests-statics")]
        [Authorize(Policy = "IsAdmin")]
        public async Task<IActionResult> GetServiceWithRequestsCountPagedAsync([FromBody] ServicesWithRequestCountFilterDto filter, string sortOrder, int pageSize = 10 , int pageNum=1  )
        {
            var result = await _selfServices.GetServiceWithRequestsCountPaged(filter,pageSize,pageNum,sortOrder);

            return Ok(new ApiResponse(result));
        }

        [HttpPost("ServiceSearch")]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<ServiceDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> ServiceSearch(string keyword)
        {
            var userId = GetUserClaimByValue("user");
            var userEmail = userId + _configuration["MailDomainName"];
            var result = await _selfServices.ServiceSearch(keyword, userEmail);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get Role Members From BPM
        /// </summary>
        /// <param name="roleName"></param>
        /// <returns></returns>
        [HttpGet("GetRoleMembers")]
        public async Task<IActionResult> GetRoleMembers(string roleName)
        {
            var result = await _selfServices.GetRoleMembers(roleName);
            return Ok(new ApiResponse(result));
        }


        /// <summary>
        /// Request Service Additional Form (Calling Form builder) (Portal JWT) 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("add_visibility_fields")]
        public async Task<IActionResult> AddServiceFieldValidation(ServiceFieldVisibilityManagementDto dto)
        {
            var data = await _serviceFieldsVisibilityManagementService.AddServiceFieldValidation(dto);

            if(data)return Ok(data);
            return BadRequest();
        }

        /// <summary>
        /// Check Services availability
        /// </summary>
        /// <param name="serviceId"></param>
        /// <returns></returns>      
        [HttpGet("CheckServiceAvailability/{serviceId}")]
        [ProducesResponseType(typeof(GenericGlobalResponse<ServiceAvailabilityResponseDto>), 200)]
        public async Task<IActionResult> CheckServiceAvailability(Guid serviceId)
        {
            var result = await _selfServices.CheckServiceAvailabilityAsync(serviceId);
            return Ok(new ApiResponse(result));
        }


        /// <summary>
        /// Request Service Additional Form (Calling Form builder) (Portal JWT) 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("get_visibility_fields")]
        public async Task<IActionResult> GetServiceFieldValidation(Guid serviceId,string fieldId)
        {
            var userId = GetUserClaimByValue("user");
            var userEmail = userId + _configuration["MailDomainName"];
            var data = await _serviceFieldsVisibilityManagementService.GetServiceFieldValidation(userEmail, serviceId,fieldId);

            return Ok(data);
           
        }
    }
}
