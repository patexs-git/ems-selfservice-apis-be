using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesRequestedForHiringService.Dto
{
    public class ExcelReportVacanciesReqForHiringRequest
    {
        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("RequestFrom")]
        public DateTime? DateRequestFrom { get; set; }
        [JsonProperty("RequestTo")]
        public DateTime? DateRequestTo { get; set; }
        [JsonProperty("location")]
        public string Location { get; set; }
        [JsonProperty("role")]
        public string RoleCode { get; set; }
        [JsonIgnore]
        public string UserEmail { get; set; }
    }
}
