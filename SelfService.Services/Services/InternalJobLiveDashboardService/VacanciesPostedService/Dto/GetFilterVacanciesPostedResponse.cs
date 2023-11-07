using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesPostedService.Dto
{
    public class GetFilterVacanciesPostedResponse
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
        [JsonProperty("hrbpName")]
        public string HRBPName { get; set; }
        [JsonProperty("hirManagerEn")]
        public string HiringManagerEn { get; set; }
        [JsonProperty("hirManagerAr")]
        public string HiringManagerAr { get; set; }
        [JsonProperty("postingStatus")]
        public string PostingStatus { get; set; }
        [JsonProperty("startPostingDate")]
        public string StartPostingDate { get; set; }
        [JsonProperty("endingPostingDate")]
        public string EndingPostingDate { get; set; }
        [JsonProperty("slaStatus")]
        public string SLAStatus { get; set; }
        [JsonProperty("coStatus")]
        public string StatusCode { get; set; }
    }
}
