using SelfService.Domain.DTO.Leaves;
using Swashbuckle.AspNetCore.Annotations;

namespace SelfService.Domain.DTO
{
    public class EditEmployeeLeaveRequestDto : AddEmployeeLeaveSapRequestDto
    {
        public string externalCode { get; set; }
    }
}