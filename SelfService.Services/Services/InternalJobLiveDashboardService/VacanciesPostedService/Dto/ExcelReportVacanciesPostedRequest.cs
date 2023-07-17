using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.VacanciesPostedService.Dto
{
    public class ExcelReportVacanciesPostedRequest
    {
        //public int Skip { get; set; }
        //public int Take { get; set; }
        [JsonProperty("position")]
        public string Position { get; set; }
        [JsonProperty("location")]
        public string Location { get; set; }
        //[JsonProperty("dateOfPosting")]
        //public DateTime? DateOfPosting { get; set; }
        //[JsonProperty("dateOfClose")]
        //public DateTime? DateOfClose { get; set; }
        [JsonProperty("dateOfPostingFrom")]
        public DateTime? DateOfPostingFrom { get; set; }
        [JsonProperty("dateOfPostingTo")]
        public DateTime? DateOfPostingTo { get; set; }

        [JsonProperty("dateOfCloseFrom")]
        public DateTime? DateOfCloseFrom { get; set; }
        [JsonProperty("dateOfCloseTo")]
        public DateTime? DateOfCloseTo { get; set; }
        [JsonProperty("role")]
        public string RoleCode { get; set; }
        [JsonIgnore]
        public string UserEmail { get; set; }
    }
}
