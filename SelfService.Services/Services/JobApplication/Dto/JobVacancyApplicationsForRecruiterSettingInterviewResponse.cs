using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace SelfService.Services.Services.JobApplication.Dto
{
    public class JobVacancyApplicationsForRecruiterSettingInterviewResponse
    {
        [JsonProperty("hasJobVacInterview")]
        public bool? HasJobVacancyInterview { get; set; }
        [JsonProperty("hasJobVacAssessment")]
        public bool? HasJobVacancyAssessment { get; set; }
        [JsonProperty("canRecApprove")]
        public bool CanRecruiterApprove { get; set; }
        [JsonProperty("jobVacAppsForRecruiterSchedInterview")]
        public List<JobVacancyApplicationsForRecruiterSettingInterview> JobVacancyApplicationsForRecruiterSettingInterview { get; set; }
    }

    public class JobVacancyApplicationsForRecruiterSettingInterview
    {
        public Guid Id { get; set; }
        [JsonProperty("reqOrder")]
        public string RequestOrder { get; set; }
        [JsonProperty("empNameEn")]
        public string EmployeeNameEn { get; set; }
        [JsonProperty("empNameAr")]
        public string EmployeeNameAr { get; set; }
        [JsonProperty("interJobScore")]
        public double? InternalJobScoring { get; set; }
        [JsonProperty("spicialCaseScore")]
        public double? SpecialCaseScoring { get; set; }
        [JsonProperty("tieBreakScore")]
        public double? TieBreakScoring { get; set; }
        [JsonProperty("totalScore")]
        public double? TotalScore
        {
            get { return Math.Round((InternalJobScoring ?? 0) + (SpecialCaseScoring ?? 0), 3); }
        }
        [JsonProperty("isInterviewsDone")]
        public bool? IsInterviewsDone { get; set; }
        [JsonProperty("isAssessmentDone")]
        public bool? IsAssessmentDone { get; set; }
        [JsonProperty("interviewRes")]
        public double? InterviewResult { get; set; }
        [JsonProperty("interviewDate")]
        public DateTime? InterviewDate { get; set; }
        [JsonProperty("isMatch")]
        public bool? IsMatch { get; set; }
        public string BpmTaskId { get; set; }
        public bool? IsOwner { get; set; }
    }
}
