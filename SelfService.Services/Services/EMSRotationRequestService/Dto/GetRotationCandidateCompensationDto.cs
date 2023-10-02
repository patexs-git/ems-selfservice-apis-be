using Newtonsoft.Json;
using SelfService.Services.InternalServices.CompensationInternalService.Dto;
using SelfService.Services.InternalServices.EMSRotationRequestInternalService.Dto;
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
        [JsonProperty("currentCompensation")]
        public CurrentEmployeeCompensationDto CurrentEmployeeCompensation { get; set; }
        [JsonProperty("autoCompensation")]
        public AutoFutureEmployeeCompensationDto AutoFutureEmployeeCompensation { get; set; }
        [JsonProperty("futureCompensation")]
        public FutureEmployeeCompensationDto FutureEmployeeCompensation { get; set; }
    }
}
