using Newtonsoft.Json;
using SelfService.Integration.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard
{
    public class DashboardRequestsStatusesCountsResponse : BpmCommonResponse
    {
        public class DashboardOutput
        {
            [JsonProperty("count")]
            public string Count { get; set; }
            [JsonProperty("statusEn")]
            public string StatusEn { get; set; }
            [JsonProperty("statusAr")]
            public string StatusAr { get; set; }

            public string Status
            {
                get
                {
                    return Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? StatusEn
                : StatusAr;
                }
            }
        }
        [JsonProperty("Dashboard_Output")]
        public List<DashboardOutput> Dashboard_Output { get; set; }
    }
}
