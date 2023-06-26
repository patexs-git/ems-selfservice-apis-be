using Newtonsoft.Json;
using System;

namespace SelfService.Services.Services.JobApplication.Dto
{
    public class GetJobApplicationForExportationDto
    {
        public Guid Id { get; set; }
        [JsonProperty("requestId")]
        public string RequestOrder { get; set; }
        [JsonProperty("employeeId")]
        public string EmployeeCode { get; set; }
        public string EmployeeNameAr { get; set; }
        public string EmployeeNameEn { get; set; }
        public string Phone { get; set; }
        public string EmployeeEmail { get; set; }
        public string JobCode { get; set; }
        public string JobTitleEn { get; set; }
        public string JobTitleAr { get; set; }
        public string SectorEn { get; set; }
        public string SectorAr { get; set; }
        public string GeneralDepartmentEn { get; set; }
        public string GeneralDepartmentAr { get; set; }
        public string LocationEn { get; set; }
        public string LocationAr { get; set; }
        public double? InternalJobScoring { get; set; }
        public double? SpecialCaseScoring { get; set; }
        public double? InterviewResult { get; set; }
        public double? AssessmentResult { get; set; }
        public double? TotalScore
        {
            get { return ((InternalJobScoring + SpecialCaseScoring + (InterviewResult ?? 0) + (AssessmentResult ?? 0))); }
        }
        public bool? IsMatch { get; set; }
        [JsonProperty("rank")]
        public int? NewRank { get; set; }
        [JsonProperty("reasonRank")]
        public string ReasonForChangingRank { get; set; }
        public int? Yearsofexperience { get; set; }
        public string JobGrade { get; set; }
        [JsonProperty("specialization")]
        public string Major { get; set; }//Specialization
        public string Competency { get; set; }
        public string Qualification { get; set; }
        public string LinkedInLink { get; set; }
        public string HasRelatives { get; set; }
    }
}
