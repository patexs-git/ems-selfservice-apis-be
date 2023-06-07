using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInSecurityClearanceStageService.Dto
{
    public class GetFilterAppsInSecurityClearanceStageResponse
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("vacId")]
        public Guid VacancyId { get; set; }

        [JsonProperty("codVac")]
        public string Code { get; set; }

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

        [JsonProperty("recruiterNm")]
        public string RecruiterName { get; set; }

        [JsonProperty("dateOfInitaitingProcess")]
        public string DateOfInitaitingProcess { get; set; }

        [JsonProperty("slaStatus")]
        public string SLAStatus { get; set; }
    }
}
