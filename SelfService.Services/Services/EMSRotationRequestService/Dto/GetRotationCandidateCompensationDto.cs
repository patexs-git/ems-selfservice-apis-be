using System;

namespace SelfService.Services.Services.EMSRotationRequestService.Dto
{
    public class GetRotationCandidateCompensationDto
    {
        public Guid Id { get; set; }
        public string EmployeeNameEn { get; set; }
        public string EmployeeNameAr { get; set; }
        public string DepartmentAr { get; set; }
        public string DepartmentEn { get; set; }
        public string Image { get; set; }
        public string OldCompensationData { get; set; }
        public string LastCompensationData { get; set; }
    }
}
