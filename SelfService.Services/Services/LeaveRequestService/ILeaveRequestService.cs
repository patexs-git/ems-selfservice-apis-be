using System.Threading.Tasks;
using SelfService.Domain.DTO.Leaves;
using SelfService.Services.Common.Dtos.Leaves;
using Youxel.BaseServices.Models;
using Youxel.Dtos;

namespace SelfService.Services.Services.LeaveRequestService
{
    public interface ILeaveRequestService
    {
        /// <summary>
        /// Add Employee Leave Request
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="userEmail"></param>
        /// <param name="languageCode"></param>
        /// <returns></returns>
        Task<ServiceOutput> AddEmployeeLeaveAsync(EmployeeLeaveRequestDto dto, string userEmail,
            Language languageCode,string platform);

        /// <summary>
        /// Edit Employee Leave Request
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="userEmail"></param>
        /// <param name="languageCode"></param>
        /// <returns></returns>
        Task<ServiceOutput> EditLeaveRequestAsync(EmployeeLeaveRequestDto dto, string userEmail, Language languageCode, string platform);

        /// <summary>
        /// cancel Employee Leave Request
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="userEmail"></param>
        /// <param name="languageCode"></param>
        /// <returns></returns>
        Task<ServiceOutput> CancelLeaveRequestAsync(EmployeeLeaveRequestDto dto, string userEmail,string platform,
            Language languageCode);
    }
}