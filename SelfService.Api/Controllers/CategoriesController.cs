using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Services.Services.CategoryService;
using SelfService.Services.Services.CategoryService.Dto;
using SelfService.Services.Services.CategoryService.Dto.Parameters;
using SelfService.Services.Services.SelfServicesService.Dto;
using Youxel.BaseServices.Models;
using Youxel.Dtos.RequestAndResponse;
using Youxel.Helpers.ClaimHelper;
using Youxel.Responses;
using Microsoft.Extensions.Configuration;

namespace SelfService.Api.Controllers
{
    /// <summary>
    /// Categories Controller
    /// </summary>
    public class CategoriesController : BaseController
    {
        private readonly ICategoryService _categoryService;
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Constructor
        /// </summary>
        public CategoriesController(ICategoryService categoryService, IConfiguration configuration)
        {
            _categoryService = categoryService;
            _configuration = configuration;
        }

        /// <summary>
        /// Get By Id (Portal / Admin  JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(GenericGlobalResponse<CategoryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var result = await _categoryService.GetByIdAsync(id);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// 
        /// Get All (Portal / Admin  JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<CategoryDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _categoryService.GetAllAsync();
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get All Parent Categories For Admin (Admin  JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<CategoryDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllCategoriesForAdmin()
        {
            var result = await _categoryService.GetAllParentCategoriesForAdmin();
            return Ok(new ApiResponse(result));
        }


        /// <summary>
        /// Get SubCategories By Parent Category Id
        /// If Parent Id Is Null All Sub Categories Will Be Returned (Portal  JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<SubCategoryDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetBySubCategoryAsync(Guid? parentCategoryId)
        {
            var userEmail = GetUserClaimByValue("user");
            userEmail = userEmail + _configuration["MailDomainName"];
            var result = await _categoryService.GetBySubCategoryAsync(parentCategoryId,userEmail);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get SubCategories By Parent Category Id For Admin
        ///  /// If Parent Id Is Null All Sub Categories Will Be Returned (Admin  JWT)
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<SubCategoryDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetSubCategoriesAsync(Guid? parentCategoryId)
        {
            var result = await _categoryService.GetSubCategoriesAsync(parentCategoryId);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// GetAll Data paged (Admin  JWT)
        /// </summary>
        /// <param name="filter">Filter responsible for search and sort</param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<CategoryDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetPagedAsync([FromBody] BaseParam<CategoryFilter> filter)
        {
            var result = await _categoryService.GetAllPagedAsync(filter);
            return Ok(new ApiResponse(result));
        }


        /// <summary>
        /// GetAll SubCategory Data paged For Admin (Admin  JWT)
        /// </summary>
        /// <param name="filter">Filter responsible for search and sort</param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(GenericGlobalResponse<List<CategoryDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetSubCategoryPagedAsync([FromBody] BaseParam<CategoryFilter> filter)
        {
            var result = await _categoryService.GetAllSubCategoryPagedAsync(filter);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Add (Admin  JWT)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> AddAsync([FromBody] AddCategoryDto dto)
        {
            var result = await _categoryService.AddAsync(dto);
            return Ok(new ApiResponse(result));
        }


        /// <summary>
        /// Update  (Admin  JWT)
        /// </summary>
        /// <param name="model">Object content</param>
        /// <returns></returns>
        [HttpPut]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> UpdateAsync(AddCategoryDto model)
        {
            var result = await _categoryService.UpdateAsync(model);
            return Ok(new ApiResponse(result));
        }
        /// <summary>
        /// Remove  by id (Admin  JWT)
        /// </summary>
        /// <param name="id">PK</param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var result = await _categoryService.DeleteAsync(id);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Soft Remove  by id (Admin  JWT)
        /// </summary>
        /// <param name="id">PK</param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(GenericGlobalResponse<bool>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteSoftAsync(Guid id)
        {
            var result = await _categoryService.SoftDeleteAsync(id);
            return Ok(new ApiResponse(result));
        }
    }
}
