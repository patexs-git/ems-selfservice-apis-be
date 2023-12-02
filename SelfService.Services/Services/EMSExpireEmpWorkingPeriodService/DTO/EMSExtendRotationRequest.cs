using Newtonsoft.Json;
using SelfService.Integration.Repositories.EMSRepository.Dtos.Body;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSExpireEmpWorkingPeriodService.DTO
{
    public class EMSExtendRotationRequest : EMSSendTenureEndingMobilityTeamNotification
    {
        public Guid Id { get; set; }
        public bool IsExtend { get; set; }
        //[JsonProperty("emsRotationRequestId")]
        //public Guid EMSRotationRequestId {get; set;}
        //[JsonProperty("employeeId")]EMSExtendRotationRequest
        //public string EmployeeId { get; set;}
    }
}
