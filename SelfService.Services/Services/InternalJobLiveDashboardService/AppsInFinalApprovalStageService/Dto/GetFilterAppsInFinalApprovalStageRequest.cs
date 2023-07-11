using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInFinalApprovalStageService.Dto
{
    public class GetFilterAppsInFinalApprovalStageRequest
    {
        public int Skip { get; set; }
        public int Take { get; set; }

        [JsonProperty("position")]
        public List<string> Position { get; set; }

        [JsonProperty("location")]
        public List<string> Location { get; set; }

        [JsonProperty("approvalStartDateFrom")]
        public DateTime? ApprovalStartDateFrom { get; set; }

        [JsonProperty("approvalStartDateTo")]
        public DateTime? ApprovalStartDateTo { get; set; }

        [JsonProperty("sector")]
        public List<string> SectorDeputyShip { get; set; }

        [JsonProperty("approverNm")]
        public List<string> ApproverName { get; set; }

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
