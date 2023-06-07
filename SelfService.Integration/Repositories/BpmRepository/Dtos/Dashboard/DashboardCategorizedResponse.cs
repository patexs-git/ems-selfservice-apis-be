using Newtonsoft.Json;
using SelfService.Integration.Dto;
using System.Collections.Generic;
using System.Threading;
using Youxel.Dtos;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard
{
    public class DashboardCategorizedResponse : BpmCommonResponse
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class DashboardOutput
        {
            [JsonProperty("count")]
            private string Count { get; set; }
            [JsonProperty("categoryEn")]
            private string CategoryEn { get; set; }
            [JsonProperty("categoryAr")]
            private string CategoryAr { get; set; }

            public string Category
            {
                get
                {
                    return Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? CategoryEn
                : CategoryAr;
                }
            }
        }
        [JsonProperty("Dashboard_Output")]
        public List<DashboardOutput> Dashboard_Output { get; set; }
    }
}
