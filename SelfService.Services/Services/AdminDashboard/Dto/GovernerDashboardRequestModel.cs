using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.AdminDashboard.Dto
{
    public class GovernerDashboardRequestModel
    {
        public int Skip { get; set; }
        public int Take { get; set; }

        //[JsonProperty("typeName")]
        //public string TypeName { get; set; }

        [JsonProperty("requestType")]
        public string RequestType { get; set; }
        [JsonProperty("catType")]
        public string CategoryKey { get; set; }
        [JsonProperty("startDate")]
        public DateTime? StartDate { get; set; }

        [JsonProperty("endDate")]
        public DateTime? EndDate { get; set; }

        [JsonProperty("requester")]
        public List<string> Requester { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("requestStatus")]
        public int? RequestStatus { get; set; }
    }
}
