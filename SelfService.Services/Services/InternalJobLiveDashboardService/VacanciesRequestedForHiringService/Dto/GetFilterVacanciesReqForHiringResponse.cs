using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesRequestedForHiringService.Dto
{
    public class GetFilterVacanciesReqForHiringResponse
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("codVac")]
        public string Code { get; set; }


        [JsonProperty("codePositionTitle")]
        public string Position { get; set; }
        [JsonProperty("sector")]
        public string SectorDeputyShip { get; set; }
        [JsonProperty("generalDepartment")]
        public string GeneralDepartment { get; set; }
        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }
        [JsonProperty("hiringName")]
        public string HiringManagerName { get; set; }
        [JsonProperty("hrbpName")]
        public string HRBPName { get; set; }
        [JsonProperty("dateRequest")]
        public string RequestDate { get; set; }
    }
}
