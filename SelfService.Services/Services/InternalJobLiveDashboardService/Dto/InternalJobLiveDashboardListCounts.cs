using Newtonsoft.Json;
using SelfService.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfService.Services.Services.InternalJobLiveDashboardService.Dto
{
    public class InternalJobLiveDashboardListCounts
    {
        [JsonProperty("openVacCount")]
        public int OpenedVacanciesCount { get; set; }
        [JsonProperty("vacReqForHiringCount")]

        public int VacanciesRequestedForHiringCount { get; set; } 
        [JsonProperty("vacPostCount")]

        public int VacanciesPostedCount { get; set; } 
        [JsonProperty("jobAppCount")]

        public int JobApplicationsCount { get; set; } 
        [JsonProperty("appsInCurrentManagerAppStgCount")]

        public int AppsInCurrentManagerApprovalStageCount { get; set; } 
        [JsonProperty("appsInRecScreenStgCount")]

        public int AppsInRecruiterScreeningStageCount { get; set; } 
        [JsonProperty("appsInInterviewStgCount")]

        public int AppsInInterviewStageCount { get; set; } 
        [JsonProperty("appsInAssesStgCount")]

        public int AppsInAssesmentStageCount { get; set; } 
        [JsonProperty("appsInBusinessLineAppStgCount")]

        public int AppsInBusinessLineApprovalStageCount { get; set; } 
        [JsonProperty("appsInSecClearStgCount")]

        public int AppsInSecurityClearanceStageCount { get; set; } 
        [JsonProperty("appsInCompensationStgCount")]

        public int AppsInCompensationStageCount { get; set; } 
        [JsonProperty("appsInFinalAppStgCount")]

        public int AppsInFinalApprovalStageCount { get; set; } 
        [JsonProperty("handoverReqCount")]

        public int HandoverRequestCount { get; set; } 
    }
}
