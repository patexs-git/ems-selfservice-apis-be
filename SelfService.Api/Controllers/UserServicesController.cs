using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SelfService.Api.Controllers.Base;
using SelfService.Services.Services.UserFavoriteService;
using SelfService.Services.Services.UserFavoriteService.Dto;
using Youxel.Responses;

namespace SelfService.Api.Controllers
{
    /// <summary>
    /// User Services Controller
    /// </summary>
    public class UserServicesController : BaseController
    {
        private readonly IUserFavoriteService _userFavoriteService;
        /// <summary>
        /// Constructor
        /// </summary>
        public UserServicesController(IUserFavoriteService userFavoriteService)
        {
            _userFavoriteService = userFavoriteService;
        }

        /// <summary>
        /// Get User Favorite Service Details (Portal JWT - Not Used)
        /// </summary>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var result = await _userFavoriteService.GetByIdAsync(id);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Get User Favorite Services (Portal JWT  - Not Used)
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _userFavoriteService.GetAllAsync();
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Mark the Service as Favorite or UnFavorite (Portal JWT)  
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] AddUserFavoriteServiceDto dto)
        {
            var result = await _userFavoriteService.AddAsync(dto);
            return Ok(new ApiResponse(result));
        }


        /// <summary>
        /// Mark the Service as UnFavorite- used in Favorite Section (Portal JWT - Not Used)
        /// </summary>
        /// <param name="model">Object content</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(AddUserFavoriteServiceDto model)
        {
            var result = await _userFavoriteService.UpdateAsync(model);
            return Ok(new ApiResponse(result));
        }
        /// <summary>
        /// Delete User Favorite Service By service ID (Portal JWT - Not Used)  
        /// </summary>
        /// <param name="id">PK</param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var result = await _userFavoriteService.DeleteAsync(id);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Soft Delete User Favorite Service By service ID (Portal JWT) Soft Remove by id - Not Used)  
        /// Soft Remove  by id
        /// </summary>
        /// <param name="id">PK</param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSoftAsync(Guid id)
        {
            var result = await _userFavoriteService.SoftDeleteAsync(id);
            return Ok(new ApiResponse(result));
        }

        /// <summary>
        /// Mark the Service as Favorite or UnFavorite and Favorite Services Count Is Limited (Portal JWT)  
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddService([FromBody] AddUserFavoriteServiceDto dto)
        {
            var result = await _userFavoriteService.AddService(dto);
            return Ok(new ApiResponse(result));
        }
    }
}
