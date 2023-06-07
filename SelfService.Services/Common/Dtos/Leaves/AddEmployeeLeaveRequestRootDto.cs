using System.Collections.Generic;
using SelfService.Domain.DTO;
using SelfService.Domain.DTO.Leaves;

namespace SelfService.Services.Common.Dtos.Leaves
{
    public class AddEmployeeLeaveRequestRootDto
    {
        public List<InitiateRequestDto> Payload { get; set; }
        public AddEmployeeLeaveSapRequestDto LeaveRequest { get; set; }
    }

    public class EditEmployeeLeaveRequestRootDto
    {
        public List<InitiateRequestDto> Payload { get; set; }
        public EditEmployeeLeaveRequestDto LeaveRequest { get; set; }
    }
}