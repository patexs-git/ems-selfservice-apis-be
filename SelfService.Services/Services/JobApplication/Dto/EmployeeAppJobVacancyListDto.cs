using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.JobApplication.Dto
{
    public class EmployeeAppJobVacancyListDto
    {
        [JsonProperty("id")]
        public Guid id { get; set; }
        [JsonProperty("codVac")]
        public string Code { get; set; }
        [JsonProperty("jobTitlAr")]
        public string jobTitleAr { get; set; }
        [JsonProperty("jobTitlEn")]
        public string jobTitleEn { get; set; }
        [JsonProperty("deptAr")]
        public string DepartmentAR { get; set; }
        [JsonProperty("deptEn")]
        public string DepartmentEN { get; set; }
        [JsonProperty("crtionDt")]
        public DateTime CreatedDate { get; set; }
        [JsonProperty("appSts")]
        public string RequestStatus { get; set; }
        [JsonProperty("stsCode")]
        public string StatusCode { get; set; }

        [JsonProperty("reqOrder")]
        public string RequestOrder { get; set; }

        [JsonProperty("comment")]
        public string Comment { get; set; }

    }
}
