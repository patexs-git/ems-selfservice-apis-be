using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.AppsInRecruiterScreeningStageService.Dto
{
    public class GetFilterAppsInRecruiterScreeningStgResponse
    {

        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("codVac")]
        public string Code { get; set; }

        [JsonProperty("positionTitle")]
        public string Position { get; set; }

        [JsonProperty("sector")]
        public string SectorDeputyShip { get; set; }

        [JsonProperty("generalDepartment")]
        public string GeneralDepartment { get; set; }

        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("recruiterName")]
        public string RecruiterName { get; set; }

        [JsonProperty("screeningStartDate")]
        public string ScreeningStartDate { get; set; }

        [JsonProperty("slaStatus")]
        public string SLAStatus { get; set; }
    }
}
