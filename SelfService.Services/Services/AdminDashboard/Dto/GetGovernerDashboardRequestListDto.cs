using Newtonsoft.Json;
using System;
using Youxel.Entities;

namespace SelfService.Services.Services.AdminDashboard.Dto
{
    public class GetGovernerDashboardRequestListDto : IEntityDto<Guid?>
    {
        [JsonProperty("id")]
        public Guid? Id { get; set; }
        [JsonProperty("reqId")]
        public Guid RequestId { get; set; }
        [JsonProperty("reqOrder")]
        public string RequestOrder { get; set; }
        [JsonProperty("curSectorName")]
        public string CurrentSectorName { get; set; }
        [JsonProperty("newSectorName")]
        public string NewSectorName { get; set; }
        [JsonProperty("jobTitle")]
        public string JobTitle { get; set; }
        [JsonProperty("requesterName")]
        public string EmployeeName { get; set; }
        [JsonProperty("currentLocationName")]
        public string CurrentLocationName { get; set; }
        [JsonProperty("desiredLocationName")]
        public string NewLocationName { get; set; }
        [JsonProperty("typeName")]
        public string SpecialCaseTypeName { get; set; }
        [JsonProperty("medRiskStsName")]
        public string MedicalRiskStatusName { get; set; }
        [JsonProperty("reason")]
        public string CaseDescription { get; set; }
        [JsonProperty("arStatus")]
        public string ArStatus { get; set; }
        [JsonProperty("enStatus")]
        public string EnStatus { get; set; }
        [JsonProperty("coStatus")]
        public string StatusCode { get; set; }
        [JsonProperty("roleRejec")]
        public string RoleRejection { get; set; }
    }
}
