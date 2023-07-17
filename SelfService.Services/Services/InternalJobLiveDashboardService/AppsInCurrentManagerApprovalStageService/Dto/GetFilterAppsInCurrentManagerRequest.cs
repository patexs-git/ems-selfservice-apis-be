using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCurrentManagerApprovalStageService.Dto
{
    public class GetFilterAppsInCurrentManagerRequest
    {
        public int Skip { get; set; }
        public int Take { get; set; }

        [JsonProperty("position")]
        public List<string> Position { get; set; }

        [JsonProperty("location")]
        public List<string> Location { get; set; }

        [JsonProperty("dateOfAppFrom")]
        public DateTime? DateOfApplicationFrom { get; set; }

        [JsonProperty("dateOfAppTo")]
        public DateTime? DateOfApplicationTo { get; set; }

        [JsonProperty("sector")]
        public List<int?> Sector { get; set; }

        [JsonProperty("managerNm")]
        public List<string> ManagerName { get; set; }

        [JsonProperty("employeeNm")]
        public List<string> EmployeeName { get; set; }

        [JsonProperty("slaStatus")]
        public string SLAStatus { get; set; }

        // search fileds 
        [JsonProperty("search")]
        public string Search { get; set; }
        [JsonProperty("role")]
        public string RoleCode { get; set; }
        [JsonIgnore]
        public string UserEmail { get; set; }
    }
}
