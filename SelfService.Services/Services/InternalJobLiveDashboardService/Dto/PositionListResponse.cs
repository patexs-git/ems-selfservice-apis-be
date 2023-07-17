using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.Dto
{
    public class PositionListResponse
    {
        [JsonProperty("id")]
        public string JobTitleId { get; set; }
        [JsonProperty("nameEn")]
        public string JobTitleEN { get; set; }
        [JsonProperty("nameAr")]
        public string JobTitleAR { get; set; }
    }
}
