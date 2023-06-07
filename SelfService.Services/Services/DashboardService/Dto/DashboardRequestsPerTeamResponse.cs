using Newtonsoft.Json;
using SelfService.Integration.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace SelfService.Services.Services.DashboardService.Dto
{
    public class DashboardRequestsPerTeamResponse : BpmCommonResponse
    {
        public class DashboardRequestsPerTeam
        {
            public string RequestID { get; set; }
            public string CreatedDate { get; set; }
            public string ModifiedDate { get; set; }
            public string UserID { get; set; }
            public string StatusEn { get; set; }
            public string StatusAr { get; set; }
            public string RequestTypeEn { get; set; }
            public string RequestTypeAr { get; set; }
            public string RequestCategoryEn { get; set; }
            public string RequestCategoryAr { get; set; }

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
        public List<DashboardRequestsPerTeam> dashboardRequestsPerTeam { get; set; }
    }

}
