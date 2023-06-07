using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInBusinessLineApprovalStageService.Dto
{
    public class ExcelReportAppsInBusinessLineApprovalStgResponse
    {

        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("sector")]
        public string SectorDeputyShip { get; set; }

        [JsonProperty("generalDepartment")]
        public string GeneralDepartment { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("empIdEmpName")]
        public string Employee { get; set; }

        [JsonProperty("currentLevel1")]
        public string CurrentSectorDeputyShip { get; set; }

        [JsonProperty("currentLevel2")]
        public string CurrentGeneralDepartment { get; set; }

        [JsonProperty("currentLocation")]
        public string CurrentLocation { get; set; }

        [JsonProperty("approverNm")]
        public string ApproverName { get; set; }

        [JsonProperty("approvalStartDate")]
        public string ApprovalStartDate { get; set; }

        [JsonProperty("slaStatus")]
        public string SLAStatus { get; set; }
    }
}
