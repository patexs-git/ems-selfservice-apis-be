using System.Threading.Tasks;
using SelfService.Domain.DTO;
using SelfService.Domain.Dto.Leaves;
using SelfService.Domain.DTO.Leaves;
using Youxel.Dtos.RequestAndResponse;

namespace SelfService.Integration.Repositories.LeaveRepository
{
    public interface ILeaveIntegrationRepository
    {
        Task<AddEmployeeLeaveResponseDto> AddEmployeeLeave(AddEmployeeLeaveSapRequestDto employeeLeavesPostRequestDto, string userId);

        Task<AddEmployeeLeaveResponseDto> EditEmployeeLeavePut(EditEmployeeLeaveRequestDto employeeLeavesPostRequestDto, string leaveId,
            string employeeId);

        Task<AddEmployeeLeaveResponseDto> EditEmployeeLeavePatch(
            EditEmployeeLeaveRequestDto employeeLeavesPostRequestDto, string employeeId);

        Task<AttachmentResponse> GetSapAttachment(string employeeId, string attachmentId);
        Task<PutEmployeeQuotaResponseDto> PutQuota(string employeeId, PutEmployeeQuotaRequestDto putEmployeeQuotaRequestDto);
        Task<AddEmployeeLeaveResponseDto> UpdateEmployeeLeave(string employeeId, string leaveType, string externalCode);
        Task<ContinueEducationCheckResponseDto> IsValidStudyExamLeave(string employeeId, string startDate, string endDate);
    }


}