using Newtonsoft.Json;
using SelfService.Integration.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard
{
    public class VPDashboardRequestsStatusesCountsResponse_Chart : BpmCommonResponse
    {
        public class DashboardOutput
        {
            [JsonProperty("count")]
            public string Count { get; set; }
            [JsonProperty("StatusId")]
            public string StatusId { get; set; }
            [JsonProperty("NameAr")]
            public string NameAr { get; set; }
            [JsonProperty("NameEn")]
            public string NameEn { get; set; }
        }
        [JsonProperty("VPdashboard_Output")]
        public List<DashboardOutput> VPdashboard_Output { get; set; }
    }
}
