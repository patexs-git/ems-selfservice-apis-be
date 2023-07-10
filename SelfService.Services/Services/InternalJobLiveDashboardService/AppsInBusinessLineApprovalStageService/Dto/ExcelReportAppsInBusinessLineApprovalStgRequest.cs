using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInBusinessLineApprovalStageService.Dto
{
    public class ExcelReportAppsInBusinessLineApprovalStgRequest
    {
        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("sector")]
        public string SectorDeputyShip { get; set; }

        [JsonProperty("approvalStartDateFrom")]
        public DateTime? ApprovalStartDateFrom { get; set; }

        [JsonProperty("approvalStartDateTo")]
        public DateTime? ApprovalStartDateTo { get; set; }
        [JsonProperty("role")]
        public string RoleCode { get; set; }
        [JsonIgnore]
        public string UserEmail { get; set; }
    }
}
