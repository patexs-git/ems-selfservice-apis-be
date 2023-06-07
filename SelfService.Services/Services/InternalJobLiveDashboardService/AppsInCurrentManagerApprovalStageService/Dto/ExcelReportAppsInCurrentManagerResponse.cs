using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInCurrentManagerApprovalStageService.Dto
{
    public class ExcelReportAppsInCurrentManagerResponse
    {
        [JsonProperty("codePosition")]
        public string Position { get; set; }
        //[JsonProperty("code")]
        //public string Code { get; set; }
        //[JsonProperty("position")]
        //public string Position { get; set; }

        [JsonProperty("sector")]
        public string SectorDeputyShip { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("empIdEmpName")]
        public string Employee { get; set; }

        [JsonProperty("managerName")]
        public string ManagerName { get; set; }

        [JsonProperty("currentLevel1")]
        public string CurrentSectorDeputyShip { get; set; }

        [JsonProperty("currentLevel2")]
        public string CurrentGeneralDepartment { get; set; }

        [JsonProperty("currentLocation")]
        public string CurrentLocation { get; set; }

        [JsonProperty("dateOfApplication")]
        public string DateOfApplication { get; set; }

        [JsonProperty("slaStatus")]
        public string SLAStatus { get; set; }
    }
}
