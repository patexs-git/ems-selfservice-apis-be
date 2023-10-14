using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSExpireEmpWorkingPeriodService.DTO
{
    public class EMSExtendRotationRequest
    {
        public Guid Id { get; set; }
        public bool IsExtend { get; set; }
        //[JsonProperty("emsRotationRequestId")]
        //public Guid EMSRotationRequestId {get; set;}
        //[JsonProperty("employeeId")]
        //public string EmployeeId { get; set;}
    }
}
