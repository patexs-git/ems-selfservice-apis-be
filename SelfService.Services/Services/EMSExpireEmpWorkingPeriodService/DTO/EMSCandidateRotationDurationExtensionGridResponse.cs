using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSExpireEmpWorkingPeriodService.DTO
{
    public class EMSCandidateRotationDurationExtensionGridResponse
    {
        [JsonProperty("employeeId")]
        public string EmployeeId { get; set; }
        [JsonProperty("employeeNameAr")]
        public string EmployeeNameAr { get; set; }
        [JsonProperty("EmployeeNameEn")]
        public string EmployeeNameEn { get; set; }
        [JsonProperty("jobCode")]
        public string JobCode { get; set; }
        [JsonProperty("jobTitleAr")]
        public string JobTitleAr { get; set; }
        [JsonProperty("jobTitleEn")]
        public string JobTitleEn { get; set; }
        [JsonProperty("locationId")]
        public string LocationId { get; set; }
        [JsonProperty("locationAr")]
        public string LocationAr { get; set; }
        [JsonProperty("locationEn")]
        public string LocationEn { get; set; }
        [JsonProperty("tenureEndDate")]
        public DateTime? TenureEndDate { get; set; }

    }
}
