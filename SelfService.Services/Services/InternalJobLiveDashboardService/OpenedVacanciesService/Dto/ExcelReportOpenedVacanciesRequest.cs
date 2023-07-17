using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.OpenedVacanciesService.Dto
{
    public class ExcelReportOpenedVacanciesRequest
    {
        //public int Skip { get; set; }
        //public int Take { get; set; }
        [JsonProperty("position")]
        public string Position { get; set; } 

        [JsonProperty("createdDateFrom")]
        public DateTime? CreatedDateFrom { get; set; }
        [JsonProperty("createdDateTo")]
        public DateTime? CreatedDateTo { get; set; }
        [JsonProperty("location")]
        public string Location { get; set; }
        [JsonProperty("role")]
        public string RoleCode { get; set; }
        [JsonIgnore]
        public string UserEmail { get; set; }
    


        //[JsonProperty("requester")]
        //public List<string> Requester { get; set; }

        //[JsonProperty("requestId")]
        //public string RequestId { get; set; }

        //[JsonProperty("requestStatus")]
        //public List<int?> RequestStatus { get; set; }

        //// custom filed 
        //[JsonProperty("position")]
        //public string Position { get; set; }
        //[JsonProperty("level1")]
        //public string Level1 { get; set; }
        //[JsonProperty("level2")]
        //public string Level2 { get; set; }
        //[JsonProperty("level3")]
        //public string Level3 { get; set; }
        //[JsonProperty("allTypes")]
        //public string AllTypes { get; set; }

    }
}
