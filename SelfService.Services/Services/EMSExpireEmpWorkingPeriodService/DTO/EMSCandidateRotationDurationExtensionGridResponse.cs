using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.EMSExpireEmpWorkingPeriodService.DTO
{
    public class EMSCandidateRotationDurationExtensionGridResponse
    {
        public Guid Id { get; set; }
        //[JsonProperty("empId")]
        public string EmployeeId { get; set; }
        //[JsonProperty("empNameEn")]
        public string EmployeeNameAr { get; set; }
        //[JsonProperty("empNameAr")]
        public string EmployeeNameEn { get; set; }
        //[JsonProperty("jobCode")]
        public string JobCode { get; set; }
        //[JsonProperty("jobTitleAr")]
        public string JobTitleAr { get; set; }
        //[JsonProperty("jobTitleEn")]
        public string JobTitleEn { get; set; }
        //[JsonProperty("locCode")]
        public string LocationId { get; set; }
        //[JsonProperty("locAr")]
        public string LocationAr { get; set; }
        //[JsonProperty("locEn")]
        public string LocationEn { get; set; }
        //[JsonProperty("tenEndDt")]
        public DateTime? TenureEndDate { get; set; }
        public bool MyProperty { get; set; }
        public string IsExtended { get; set; }

    }
}
