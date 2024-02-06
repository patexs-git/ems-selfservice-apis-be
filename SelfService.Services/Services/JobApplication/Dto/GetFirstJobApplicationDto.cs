using Newtonsoft.Json;
using System;

namespace SelfService.Services.Services.JobApplication.Dto
{
    public class GetFirstJobApplicationDto
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }
        [JsonProperty("reqOrder")]
        public string RequestOrder { get; set; }
        [JsonProperty("empNameEn")]
        public string EmployeeNameEn { get; set; }
        [JsonProperty("empNameAr")]
        public string EmployeeNameAr { get; set; }
        [JsonProperty("jobCode")]
        public string JobCode { get; set; }
        [JsonProperty("jobTitleEn")]
        public string JobTitleEn { get; set; }
        [JsonProperty("jobTitleAr")]
        public string JobTitleAr { get; set; }
        [JsonProperty("sectorEn")]
        public string SectorEn { get; set; }
        [JsonProperty("sectorAr")]
        public string SectorAr { get; set; }
        [JsonProperty("locationEn")]
        public string LocationEn { get; set; }
        [JsonProperty("locationAr")]
        public string LocationAr { get; set; }
        [JsonProperty("interJobScore")]
        public double? InternalJobScoring { get; set; }
        [JsonProperty("spicialCaseScore")]
        public double? SpecialCaseScoring { get; set; }
        [JsonProperty("tieBreakScore")]
        public double? TieBreakScoring { get; set; }
        [JsonProperty("assessmentResult")]
        public double? AssessmentResult { get; set; }
        [JsonProperty("interviewRes")]
        public double? InterviewResult { get; set; }
        [JsonProperty("totalScore")]
        public double? TotalScore
        {
            get { return Math.Round((InternalJobScoring ?? 0) + (SpecialCaseScoring ?? 0) + (InterviewResult ?? 0) + (AssessmentResult ?? 0), 3); }
        }
        [JsonProperty("rank")]
        public int? Rank { get; set; }
        [JsonProperty("newRank")]
        public int? NewRank { get; set; }
        [JsonProperty("reasonForChangingRank")]
        public string ReasonForChangingRank { get; set; }
        public bool? IsClear { get; set; }
        public bool IsWithdrawal { get; set; }
    }
}
