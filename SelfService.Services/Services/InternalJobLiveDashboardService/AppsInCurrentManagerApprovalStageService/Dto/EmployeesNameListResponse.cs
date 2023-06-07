using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCurrentManagerApprovalStageService.Dto
{
    public class EmployeesNameListResponse
    {
        [JsonProperty("nameAr")]
        public string EmployeeNameAr { get; set; }

        [JsonProperty("nameEn")]
        public string EmployeeNameEn { get; set; }

        [JsonProperty("id")]
        public string EmployeeNameId { get; set; }
    }
}
