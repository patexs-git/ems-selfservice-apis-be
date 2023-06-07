using Newtonsoft.Json;
using SelfService.Entities.Entities;
using SelfService.Integration.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace SelfService.Integration.Repositories.BpmRepository.Dtos.Dashboard
{
    public class DashboardRequestsPerTeamResponse : BpmCommonResponse
    {
        public class DashboardOutput
        {
            [JsonProperty("requestID")]
            private string RequestID { get; set; }
            [JsonProperty("createdDate")]
            private string CreatedDate { get; set; }
            [JsonProperty("modifiedDate")]
            private string ModifiedDate { get; set; }
            [JsonProperty("userID")]
            private string UserID { get; set; }
            [JsonProperty("statusEn")]
            private string StatusEn { get; set; }
            [JsonProperty("statusAr")]
            private string StatusAr { get; set; }
            [JsonProperty("requestTypeEn")]
            private string RequestTypeEn { get; set; }
            [JsonProperty("requestTypeAr")]
            private string RequestTypeAr { get; set; }
            [JsonProperty("requestCategoryEn")]
            private string RequestCategoryEn { get; set; }
            [JsonProperty("requestCategoryAr")]
            private string RequestCategoryAr { get; set; }


            public string Status
            {
                get
                {
                    return Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? StatusEn
                : StatusAr;
                }
            }
            public string RequestType
            {
                get
                {
                    return Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? RequestTypeEn
                : RequestTypeAr;
                }
            }
            public string RequestCategory
            {
                get
                {
                    return Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "en"
                ? RequestCategoryEn
                : RequestCategoryAr;
                }
            }
        }
        [JsonProperty("Dashboard_Output")]
        public List<DashboardOutput> Dashboard_Output { get; set; }
    }
}
