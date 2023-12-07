using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSExpireEmpWorkingPeriodService.DTO
{
    public class EMSCandidateRotationDurationExtensionResponse
    {
        [JsonProperty("templateCode")]
        public string TemplateCode { get; set; }
        [JsonProperty("managers")]
        public List<Managers> Managers { get; set; }
    }
    public class Managers
    {
        [JsonProperty("employeeId")]
        public string EmployeeId { get; set; } 
        [JsonProperty("employeeNameAr")]
        public string EmployeeNameAr { get; set; }
        [JsonProperty("employeeNameEn")]
        public string EmployeeNameEn { get; set; }
        [JsonProperty("managerId")]
        public string ManagerId { get; set; }
        [JsonProperty("managerNameEn")]
        public string ManagerNameEn { get; set; }
        [JsonProperty("managerNameAr")]
        public string ManagerNameAr { get; set; }
        public string JobCode { get; set; }
        public string JobTitleAr { get; set; }
        public string JobTitleEn { get; set; }
        public DateTime? TenureEndDate { get; set; }
    }//
}
